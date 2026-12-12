using System;
using System.Web.UI.WebControls;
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

        protected void Page_Load(object sender, EventArgs e)
        {
            Title = (string)GetGlobalResourceObject("TextosWeb", "CambiarContrasenaTituloPagina");

            if (!IsPostBack && long.TryParse(User.Identity.Name, out long usuarioId))
            {
                try
                {
                    if (!UsuarioService.ObtenerPerfil(usuarioId).TieneContrasenaLocal)
                    {
                        Response.Redirect(ResolveUrl("~/Pages/Usuarios/MiPerfil.aspx"));
                        return;
                    }
                }
                catch (InstanceNotFoundException)
                {
                    FormsAuthentication.SignOut();
                    Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
                    return;
                }
            }

            string textoMostrar = (string)GetGlobalResourceObject("TextosWeb", "VerContrasena");
            string textoOcultar = (string)GetGlobalResourceObject("TextosWeb", "OcultarContrasena");

            foreach (Button boton in new[] { btnVerContrasena1, btnVerContrasena0, btnVerContrasena })
            {
                boton.Attributes["data-texto-mostrar"] = textoMostrar;
                boton.Attributes["data-texto-ocultar"] = textoOcultar;
                boton.Attributes["aria-label"] = boton.Attributes["data-texto-mostrar"];
                boton.ToolTip = boton.Attributes["data-texto-mostrar"];
            }
        }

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
                LblErrorContrasena.Text = (string)GetGlobalResourceObject("TextosWeb", "CambioCamposObligatorios");
                return;
            }

            if (nueva != confirmacion)
            {
                LblErrorContrasena.Text = (string)GetGlobalResourceObject("TextosWeb", "CambioContrasenasDistintas");
                return;
            }

            if (nueva == actual)
            {
                LblErrorContrasena.Text = (string)GetGlobalResourceObject("TextosWeb", "CambioContrasenaRepetida");
                return;
            }

            if (nueva.Length > 30)
            {
                LblErrorContrasena.Text = (string)GetGlobalResourceObject("TextosWeb", "CambioContrasenaLarga");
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
                LblErrorContrasena.Text = (string)GetGlobalResourceObject("TextosWeb", "CambioContrasenaActualIncorrecta");
                return;
            }
            catch (InstanceNotFoundException)
            {
                FormsAuthentication.SignOut();
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
                return;
            }

            Session["MensajeCambioPerfil"] = (string)GetGlobalResourceObject("TextosWeb", "CambioContrasenaCorrecto");
            Response.Redirect(ResolveUrl("~/Pages/Usuarios/MiPerfil.aspx"));
        }
    }
}
