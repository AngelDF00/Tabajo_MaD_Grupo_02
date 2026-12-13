using System;
using System.Web.UI.WebControls;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Vendedores
{
    public partial class Perfil : System.Web.UI.Page
    {
        private const int TamanoPagina = 2;

        [Inject]
        public IValoracionService ValoracionService { get; set; }

        [Inject]
        public IUsuarioService UsuarioService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            long vendedorId;
            if (!long.TryParse(Request.QueryString["vendedorId"], out vendedorId) || vendedorId <= 0)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "VendedorInvalido"));
                return;
            }

            try
            {
                PerfilUsuario vendedor = UsuarioService.ObtenerPerfil(vendedorId);
                lblLoginVendedor.Text = Server.HtmlEncode(vendedor.Login);

                long usuarioActualId = 0;
                bool estaAutenticado = User != null &&
                                       User.Identity != null &&
                                       User.Identity.IsAuthenticated &&
                                       long.TryParse(User.Identity.Name, out usuarioActualId) &&
                                       usuarioActualId > 0;

                bool esPropioPerfil = estaAutenticado && usuarioActualId == vendedorId;

                bool hayProducto = long.TryParse(Request.QueryString["productoId"], out long productoId) &&
                                   productoId > 0;
                if (hayProducto)
                {
                    lnkVolverProducto.NavigateUrl = "~/Pages/Productos/Detalle.aspx?productoId=" +
                        productoId.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    enlaceVolverProducto.Visible = true;
                }

                if (!esPropioPerfil && hayProducto)
                {
                    lnkValorarProducto.NavigateUrl = string.Format(
                        "~/Pages/Vendedores/Valorar.aspx?productoId={0}&vendedorId={1}",
                        productoId,
                        vendedorId);
                    lnkValorarProducto.Visible = true;
                }
                else
                {
                    lnkValorarProducto.Visible = false;
                }

                int total = ValoracionService.ObtenerTotalValoracionesVendedor(vendedorId);
                double? media = ValoracionService.ObtenerMediaValoracionesVendedor(vendedorId);

                lblTotalValoraciones.Text = total.ToString();
                lblMediaValoraciones.Text = media.HasValue
                    ? string.Format("{0:0.00} / 5", media.Value)
                    : (string)GetGlobalResourceObject("TextosWeb", "VendedorMediaSinVotos");

                int ultimaPagina = Math.Max(1, (int)Math.Ceiling((double)total / TamanoPagina));
                int pagina = int.TryParse(Request.QueryString["page"], out int solicitada)
                    ? Math.Max(1, Math.Min(solicitada, ultimaPagina))
                    : 1;
                CargarValoraciones(vendedorId, pagina);
            }
            catch (InstanceNotFoundException)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "VendedorNoExiste"));
            }
            catch (Exception)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "VendedorErrorCarga"));
            }
        }

        protected void CambiarPagina(object sender, CommandEventArgs e)
        {
            if (!(ViewState["PaginaValoraciones"] is int actual) ||
                !long.TryParse(Request.QueryString["vendedorId"], out long vendedorId) || vendedorId <= 0 ||
                !int.TryParse(e.CommandArgument as string, out int desplazamiento))
            {
                return;
            }

            try
            {
                CargarValoraciones(vendedorId, actual + desplazamiento);
            }
            catch (Exception)
            {
                lblErrorValoraciones.Visible = true;
            }
        }

        private void CargarValoraciones(long vendedorId, int pagina)
        {
            Block<Valoracion> bloque =
                ValoracionService.ObtenerValoracionesVendedor(vendedorId, pagina, TamanoPagina);
            bool hayValoraciones = bloque.items.Count > 0;

            lblErrorValoraciones.Visible = false;
            lblSinValoraciones.Visible = !hayValoraciones;
            rptValoraciones.DataSource = bloque.items;
            rptValoraciones.DataBind();

            ViewState["PaginaValoraciones"] = pagina;
            btnPaginaAnterior.Visible = pagina > 1;
            btnPaginaSiguiente.Visible = bloque.existMoreItems;
            pnlPaginacion.Visible = pagina > 1 || hayValoraciones;
            litPagina.Text = string.Format((string)GetGlobalResourceObject("TextosWeb", "BuscarPagina"), pagina);
        }

        private void MostrarError(string mensaje)
        {
            pnlPerfil.Visible = false;
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }
    }
}