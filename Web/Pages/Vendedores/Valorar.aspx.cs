using System;
using System.Collections.Generic;
using System.Web;
using Es.Udc.DotNet.ModelUtil.Exceptions;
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

        private long ProductoId
        {
            get
            {
                long id;
                return long.TryParse(Request.QueryString["productoId"], out id) && id > 0 ? id : 0;
            }
        }

        private long VendedorId
        {
            get
            {
                long id;
                return long.TryParse(Request.QueryString["vendedorId"], out id) && id > 0 ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (ProductoId <= 0)
            {
                MostrarErrorFatal("No se ha especificado un producto válido para realizar la valoración.");
                return;
            }

            long? usuarioId = ObtenerUsuarioAutenticadoId();
            if (!usuarioId.HasValue)
            {
                string returnUrl = Server.UrlEncode(Request.RawUrl);
                Response.Redirect("~/Pages/Usuarios/Acceso.aspx?ReturnUrl=" + returnUrl, true);
                return;
            }

            if (IsPostBack)
            {
                return;
            }

            lblProductoId.Text = ProductoId.ToString();

            if (VendedorId > 0)
            {
                lnkVolverPerfil.NavigateUrl = string.Format(
                    "~/Pages/Vendedores/Perfil.aspx?vendedorId={0}&productoId={1}",
                    VendedorId,
                    ProductoId);

                try
                {
                    PerfilUsuario vendedor = UsuarioService.ObtenerPerfil(VendedorId);
                    lblLoginVendedor.Text = Server.HtmlEncode(vendedor.Login);
                }
                catch (InstanceNotFoundException)
                {
                    lblLoginVendedor.Text = "Vendedor #" + VendedorId;
                }
            }
            else
            {
                lblLoginVendedor.Text = "Vendedor del producto #" + ProductoId;
                lnkVolverPerfil.Visible = false;
            }
        }

        protected void btnEnviarValoracion_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            long? usuarioId = ObtenerUsuarioAutenticadoId();
            if (!usuarioId.HasValue)
            {
                string returnUrl = Server.UrlEncode(Request.RawUrl);
                Response.Redirect("~/Pages/Usuarios/Acceso.aspx?ReturnUrl=" + returnUrl, true);
                return;
            }

            if (ProductoId <= 0)
            {
                MostrarErrorFatal("No se ha especificado un producto válido.");
                return;
            }

            int voto;
            if (!int.TryParse(ddlVoto.SelectedValue, out voto) || voto < 1 || voto > 5)
            {
                MostrarErrorMensaje("El voto debe estar comprendido entre 1 y 5.");
                return;
            }

            string comentario = string.IsNullOrWhiteSpace(txtComentario.Text)
                ? null
                : txtComentario.Text.Trim();

            try
            {
                ValoracionService.ValorarVendedor(usuarioId.Value, ProductoId, voto, comentario);

                lblError.Visible = false;
                lblExito.Text = "Tu valoración se ha registrado correctamente.";
                lblExito.Visible = true;
                pnlFormularioValoracion.Visible = false;

                if (VendedorId > 0)
                {
                    Response.Redirect(string.Format("~/Pages/Vendedores/Perfil.aspx?vendedorId={0}", VendedorId), false);
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
            catch (ArgumentException ex)
            {
                MostrarErrorMensaje("Datos de valoración no válidos: " + ex.Message);
            }
            catch (KeyNotFoundException)
            {
                MostrarErrorMensaje("No se ha encontrado el producto o el usuario indicado.");
            }
            catch (InvalidOperationException)
            {
                MostrarErrorMensaje("Ya has registrado una valoración para este producto.");
            }
            catch (Exception)
            {
                MostrarErrorMensaje("Ha ocurrido un error al guardar la valoración.");
            }
        }

        private long? ObtenerUsuarioAutenticadoId()
        {
            if (User != null && User.Identity != null && User.Identity.IsAuthenticated)
            {
                long idDesdeIdentity;
                if (long.TryParse(User.Identity.Name, out idDesdeIdentity) && idDesdeIdentity > 0)
                {
                    return idDesdeIdentity;
                }
            }

            if (Session != null && Session["UsuarioId"] != null)
            {
                if (Session["UsuarioId"] is long idLong && idLong > 0)
                {
                    return idLong;
                }

                long idDesdeSession;
                if (long.TryParse(Session["UsuarioId"].ToString(), out idDesdeSession) && idDesdeSession > 0)
                {
                    return idDesdeSession;
                }
            }

            return null;
        }

        private void MostrarErrorMensaje(string mensaje)
        {
            lblExito.Visible = false;
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }

        private void MostrarErrorFatal(string mensaje)
        {
            pnlFormularioValoracion.Visible = false;
            MostrarErrorMensaje(mensaje);
        }
    }
}