using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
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

        [Inject]
        public IProductoService ProductoService { get; set; }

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

            int page = 1;
            int paginaParseada;
            bool tienePaginaExplicitamente = int.TryParse(Request.QueryString["page"], out paginaParseada) && paginaParseada > 0;
            if (tienePaginaExplicitamente)
            {
                page = paginaParseada;
            }

            bool mostrarListado =
                Request.QueryString["verTodas"] == "1" ||
                tienePaginaExplicitamente ||
                Request.QueryString["valorado"] == "1";

            try
            {
                PerfilUsuario vendedor = UsuarioService.ObtenerPerfil(vendedorId);
                lblLoginVendedor.Text = Server.HtmlEncode(vendedor.Login);

                if (Request.QueryString["valorado"] == "1")
                {
                    string mensajeExito = GetGlobalResourceObject("TextosWeb", "ValorarExito") as string;
                    lblExito.Text = Server.HtmlEncode(
                        !string.IsNullOrWhiteSpace(mensajeExito)
                            ? mensajeExito
                            : "La valoración se ha registrado correctamente.");
                    lblExito.Visible = true;
                }

                long usuarioActualId = 0;
                bool estaAutenticado = User != null &&
                                       User.Identity != null &&
                                       User.Identity.IsAuthenticated &&
                                       long.TryParse(User.Identity.Name, out usuarioActualId) &&
                                       usuarioActualId > 0;

                bool esPropioPerfil = estaAutenticado && usuarioActualId == vendedorId;

                long productoId;
                bool tieneProductoValido = false;
                if (long.TryParse(Request.QueryString["productoId"], out productoId) && productoId > 0)
                {
                    if (ProductoService != null)
                    {
                        Producto producto = ProductoService.FindById(productoId);
                        tieneProductoValido = producto != null && producto.VendedorId == vendedorId;
                    }
                    else
                    {
                        tieneProductoValido = true;
                    }
                }

                if (!esPropioPerfil && tieneProductoValido)
                {
                    lnkVolverProducto.NavigateUrl = "~/Pages/Productos/Detalle.aspx?productoId=" +
                        productoId.ToString(CultureInfo.InvariantCulture);
                    enlaceVolverProducto.Visible = true;

                    lnkValorarProducto.NavigateUrl = string.Format(
                        "~/Pages/Vendedores/Valorar.aspx?productoId={0}",
                        productoId);
                    lnkValorarProducto.Visible = true;
                }
                else
                {
                    enlaceVolverProducto.Visible = false;
                    lnkValorarProducto.Visible = false;
                }

                int total = ValoracionService.ObtenerTotalValoracionesVendedor(vendedorId);
                double? media = ValoracionService.ObtenerMediaValoracionesVendedor(vendedorId);

                lblTotalValoraciones.Text = total.ToString();
                lblMediaValoraciones.Text = media.HasValue
                    ? string.Format("{0:0.00} / 5", media.Value)
                    : (string)GetGlobalResourceObject("TextosWeb", "VendedorMediaSinVotos");

                if (!mostrarListado)
                {
                    if (total > 0)
                    {
                        string textoVerTodas = GetGlobalResourceObject("TextosWeb", "VendedorVerTodasValoraciones") as string;
                        lnkVerTodasValoraciones.Text = !string.IsNullOrWhiteSpace(textoVerTodas)
                            ? textoVerTodas
                            : "Ver todas las valoraciones";

                        string extraProducto = tieneProductoValido ? "&productoId=" + productoId : string.Empty;
                        lnkVerTodasValoraciones.NavigateUrl = string.Format(
                            "~/Pages/Vendedores/Perfil.aspx?vendedorId={0}&verTodas=1{1}#valoraciones",
                            vendedorId,
                            extraProducto);
                        lnkVerTodasValoraciones.Visible = true;
                    }

                    pnlValoraciones.Visible = false;
                    return;
                }

                pnlValoraciones.Visible = true;
                CargarValoraciones(vendedorId, page);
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
            if (pagina < 1)
            {
                pagina = 1;
            }

            Block<Valoracion> bloque =
                ValoracionService.ObtenerValoracionesVendedor(vendedorId, pagina, TamanoPagina);
            bool hayValoraciones = bloque.items != null && bloque.items.Count > 0;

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