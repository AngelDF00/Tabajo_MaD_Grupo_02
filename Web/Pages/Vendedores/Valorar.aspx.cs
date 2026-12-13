using System;
using System.Collections.Generic;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions;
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

        protected long VendedorId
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

            if (VendedorId <= 0 || ProductoId <= 0)
            {
                pnlFormularioValoracion.Visible = false;
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ValorarDatosInvalidos"));
                return;
            }

            lnkVolverPerfil.NavigateUrl = string.Format(
                "~/Pages/Vendedores/Perfil.aspx?vendedorId={0}&productoId={1}",
                VendedorId,
                ProductoId);

            try
            {
                PerfilUsuario vendedor = UsuarioService.ObtenerPerfil(VendedorId);
                lblLoginVendedor.Text = Server.HtmlEncode(vendedor.Login);
                lblProductoId.Text = ProductoId.ToString();

                long usuarioActualId;
                if (User != null &&
                    User.Identity != null &&
                    User.Identity.IsAuthenticated &&
                    long.TryParse(User.Identity.Name, out usuarioActualId) &&
                    usuarioActualId == VendedorId)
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

            if (VendedorId <= 0 || ProductoId <= 0)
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

                ValoracionService.ValorarVendedor(autorId, ProductoId, voto, comentario);

                Response.Redirect(
                    string.Format("~/Pages/Vendedores/Perfil.aspx?vendedorId={0}&productoId={1}#valoraciones",
                        VendedorId, ProductoId),
                    endResponse: false);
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