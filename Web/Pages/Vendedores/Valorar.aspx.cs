using System;
using System.Collections.Generic;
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
            if (IsPostBack)
            {
                return;
            }

            if (VendedorId <= 0 || ProductoId <= 0)
            {
                pnlFormularioValoracion.Visible = false;
                MostrarError("Debe especificarse un vendedor y un producto válidos para realizar la valoración.");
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
            }
            catch (InstanceNotFoundException)
            {
                pnlFormularioValoracion.Visible = false;
                MostrarError("El vendedor indicado no existe.");
            }
            catch (Exception)
            {
                pnlFormularioValoracion.Visible = false;
                MostrarError("Ha ocurrido un error al cargar los datos de la valoración.");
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
                MostrarError("Parámetros de valoración no válidos.");
                return;
            }

            int voto;
            if (!int.TryParse(ddlVoto.SelectedValue, out voto) || voto < 1 || voto > 5)
            {
                MostrarError("Debes seleccionar un voto entre 1 y 5.");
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
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
            }
            catch (ArgumentException ex)
            {
                MostrarError(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                MostrarError(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarError(ex.Message);
            }
            catch (Exception)
            {
                MostrarError("No se ha podido registrar la valoración.");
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

            throw new UnauthorizedAccessException("Debes iniciar sesión para valorar a un vendedor.");
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }
    }
}
