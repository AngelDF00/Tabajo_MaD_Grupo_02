using System;
using System.Web;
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
        private const int TamanoPagina = 5;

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

            int page = 1;
            int paginaParseada;
            if (int.TryParse(Request.QueryString["page"], out paginaParseada) && paginaParseada > 0)
            {
                page = paginaParseada;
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

                long productoId;
                if (!esPropioPerfil && long.TryParse(Request.QueryString["productoId"], out productoId) && productoId > 0)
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

                Block<Valoracion> bloqueValoraciones =
                    ValoracionService.ObtenerValoracionesVendedor(vendedorId, page, TamanoPagina);

                if (bloqueValoraciones.items == null || bloqueValoraciones.items.Count == 0)
                {
                    lblSinValoraciones.Visible = true;
                }
                else
                {
                    rptValoraciones.DataSource = bloqueValoraciones.items;
                    rptValoraciones.DataBind();
                }

                ConfigurarPaginacion(vendedorId, page, bloqueValoraciones.existMoreItems);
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

        private void ConfigurarPaginacion(long vendedorId, int page, bool existMoreItems)
        {
            string extraProducto = string.Empty;
            long productoId;
            if (long.TryParse(Request.QueryString["productoId"], out productoId) && productoId > 0)
            {
                extraProducto = "&productoId=" + productoId;
            }

            if (page > 1)
            {
                lnkPaginaAnterior.NavigateUrl = string.Format(
                    "~/Pages/Vendedores/Perfil.aspx?vendedorId={0}&page={1}{2}#valoraciones",
                    vendedorId,
                    page - 1,
                    extraProducto);
                lnkPaginaAnterior.Visible = true;
            }

            if (existMoreItems)
            {
                lnkPaginaSiguiente.NavigateUrl = string.Format(
                    "~/Pages/Vendedores/Perfil.aspx?vendedorId={0}&page={1}{2}#valoraciones",
                    vendedorId,
                    page + 1,
                    extraProducto);
                lnkPaginaSiguiente.Visible = true;
            }
        }

        private void MostrarError(string mensaje)
        {
            pnlPerfil.Visible = false;
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }
    }
}