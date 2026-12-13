using System;
using System.Collections.Generic;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Vendedores
{
    public partial class Valorar : System.Web.UI.Page
    {
        [Inject]
        public IValoracionService ValoracionService { get; set; }

        [Inject]
        public IUsuarioService UsuarioService { get; set; }

        [Inject]
        public IProductoService ProductoService { get; set; }

        protected long VendedorIdQuery
        {
            get
            {
                long id;
                return long.TryParse(Request.QueryString["vendedorId"], out id) && id > 0 ? id : 0;
            }
        }

        protected long ProductoId
        {
            get
            {
                long id;
                return long.TryParse(Request.QueryString["productoId"], out id) && id > 0 ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            foreach (System.Web.UI.WebControls.ListItem opcion in ddlVoto.Items)
            {
                string clave = string.IsNullOrEmpty(opcion.Value) ? "ValorarElegirVoto" : "ValorarVoto" + opcion.Value;
                opcion.Text = (string)GetGlobalResourceObject("TextosWeb", clave);
            }

            if (IsPostBack)
            {
                return;
            }

            if (ProductoId <= 0)
            {
                pnlFormularioValoracion.Visible = false;
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarDatosInvalidos"));
                return;
            }

            try
            {
                long vendedorRealId = ObtenerVendedorRealId();
                lnkVolverPerfil.NavigateUrl = ResolverUrlPerfil(vendedorRealId);

                PerfilUsuario vendedor = UsuarioService.ObtenerPerfil(vendedorRealId);
                lblLoginVendedor.Text = Server.HtmlEncode(vendedor.Login);
                lblProductoId.Text = ProductoId.ToString();

                if (User != null &&
                    User.Identity != null &&
                    User.Identity.IsAuthenticated &&
                    long.TryParse(User.Identity.Name, out long usuarioActualId) &&
                    usuarioActualId == vendedorRealId)
                {
                    pnlFormularioValoracion.Visible = false;
                    MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarPropioProducto"));
                }
            }
            catch (InstanceNotFoundException)
            {
                pnlFormularioValoracion.Visible = false;
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "VendedorNoExiste"));
            }
            catch (KeyNotFoundException)
            {
                pnlFormularioValoracion.Visible = false;
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarDatosNoDisponibles"));
            }
            catch (Exception)
            {
                pnlFormularioValoracion.Visible = false;
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarErrorCarga"));
            }
        }

        protected void btnEnviarValoracion_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            if (ProductoId <= 0)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarParametrosInvalidos"));
                return;
            }

            int voto;
            if (!int.TryParse(ddlVoto.SelectedValue, out voto) || voto < 1 || voto > 5)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarVotoInvalido"));
                return;
            }

            string comentario = string.IsNullOrWhiteSpace(txtComentario.Text)
                ? null
                : txtComentario.Text.Trim();

            try
            {
                long autorId = ObtenerUsuarioActualId();
                long vendedorRealId = ObtenerVendedorRealId();

                ValoracionService.ValorarVendedor(autorId, ProductoId, voto, comentario);

                string urlRetorno = ResolverUrlPerfil(vendedorRealId, votoGuardado: true);
                Response.Redirect(urlRetorno, endResponse: false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (UnauthorizedAccessException)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarRequiereAcceso"));
            }
            catch (ArgumentException)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarVotoInvalido"));
            }
            catch (KeyNotFoundException)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarDatosNoDisponibles"));
            }
            catch (InstanceNotFoundException)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarDatosNoDisponibles"));
            }
            catch (AutovaloracionException)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarPropioProducto"));
            }
            catch (InvalidOperationException)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarDuplicada"));
            }
            catch (Exception)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarErrorRegistro"));
            }
        }

        private long ObtenerVendedorRealId()
        {
            if (ProductoService != null && ProductoId > 0)
            {
                Producto producto = ProductoService.FindById(ProductoId);
                if (producto != null && producto.VendedorId > 0)
                {
                    return producto.VendedorId;
                }
            }

            if (VendedorIdQuery > 0)
            {
                return VendedorIdQuery;
            }

            throw new KeyNotFoundException("No se ha podido determinar el vendedor del producto.");
        }

        private string ResolverUrlPerfil(long vendedorId, bool votoGuardado = false)
        {
            string baseUrl = string.Format(
                "~/Pages/Vendedores/Perfil.aspx?vendedorId={0}&productoId={1}",
                vendedorId,
                ProductoId);

            if (votoGuardado)
            {
                baseUrl += "&valorado=1";
            }

            return baseUrl + "#valoraciones";
        }

        private long ObtenerUsuarioActualId()
        {
            if (User != null &&
                User.Identity != null &&
                User.Identity.IsAuthenticated &&
                long.TryParse(User.Identity.Name, out long usuarioId) &&
                usuarioId > 0)
            {
                return usuarioId;
            }

            throw new UnauthorizedAccessException();
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }
    }
}