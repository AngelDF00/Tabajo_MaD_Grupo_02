using System;
using System.Web.Security;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    public partial class CambiarContrasena : System.Web.UI.Page
    {
        [Inject]
        public IUsuarioService UsuarioService { get; set; }

        protected void BtnGuardarContrasena_Click(object sender, EventArgs e)
        {
            LblErrorContrasena.Text = string.Empty;

            string actual = TxtContrasenaActual.Text;
            string nueva = TxtContrasenaNueva.Text;
            string confirmacion = TxtConfirmarContrasena.Text;

            if (string.IsNullOrWhiteSpace(actual) ||
                string.IsNullOrWhiteSpace(nueva) ||
                string.IsNullOrWhiteSpace(confirmacion))
            {
                LblErrorContrasena.Text = "Completa los tres campos.";
                return;
            }

            if (nueva != confirmacion)
            {
                LblErrorContrasena.Text = "Las contraseñas nuevas no coinciden.";
                return;
            }

            if (nueva == actual)
            {
                LblErrorContrasena.Text = "La nueva contraseña debe ser distinta de la actual.";
                return;
            }

            if (nueva.Length > 30)
            {
                LblErrorContrasena.Text = "La nueva contraseña admite hasta 30 caracteres.";
                return;
            }

            if (!User.Identity.IsAuthenticated ||
                !long.TryParse(User.Identity.Name, out long usuarioId))
            {
                FormsAuthentication.SignOut();
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
                return;
            }

            try
            {
                UsuarioService.CambiarContrasena(usuarioId, actual, nueva);
            }
            catch (ContrasenaActualIncorrectaException)
            {
                LblErrorContrasena.Text = "La contraseña actual es incorrecta.";
                return;
            }
            catch (InstanceNotFoundException)
            {
                FormsAuthentication.SignOut();
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
                return;
            }

            Session["MensajeCambioPerfil"] = "La contraseña se ha cambiado correctamente.";
            Response.Redirect(ResolveUrl("~/Pages/Usuarios/MiPerfil.aspx"));
        }
    }
}
