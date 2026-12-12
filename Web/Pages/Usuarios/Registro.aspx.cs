using System;
using System.Web.UI.WebControls;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Ninject;
using System.Globalization;
using System.Threading.Tasks;
using System.Web.Security;
using System.Web.UI;
using Google.Apis.Auth;
using Newtonsoft.Json;
using PaginaMaestra = Es.Udc.DotNet.PracticaMAD.Web.Site;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    public partial class Registro : System.Web.UI.Page
    {
        [Inject]
        public IUsuarioService UsuarioService { get; set; }

        private const string ClaveNonceGoogle = "Registro.GoogleNonce";
        private const string ClaveAltaGoogle = "Registro.AltaGoogle";
        private const string ClaveFormulario = "Registro.ClaveFormulario";

        protected string GoogleClientId => IdentidadGoogle.ClientId;

        protected bool AltaGooglePendiente =>
            Session[ClaveAltaGoogle] is GoogleJsonWebSignature.Payload;

        protected override void OnInit(EventArgs e)
        {
            if (Session[ClaveFormulario] == null)
                Session[ClaveFormulario] = Guid.NewGuid().ToString("N");

            ViewStateUserKey = (string)Session[ClaveFormulario];
            base.OnInit(e);
        }

        protected string ObtenerNonceGoogle() =>
            IdentidadGoogle.ObtenerNonce(Session, ClaveNonceGoogle);

        protected void Page_Load(object sender, EventArgs e)
        {
            LinkAcceso.NavigateUrl = PaginaMaestra.ConservarDestino(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"),
                Request.QueryString["ReturnUrl"]);
            Title = (string)GetGlobalResourceObject("TextosWeb", "RegistroTituloPagina");

            string textoMostrar = (string)GetGlobalResourceObject("TextosWeb", "VerContrasena");
            string textoOcultar = (string)GetGlobalResourceObject("TextosWeb", "OcultarContrasena");

            foreach (Button boton in new[] { btnVerContrasenaReg, btnVerContrasenaReg0 })
            {
                boton.Attributes["data-texto-mostrar"] = textoMostrar;
                boton.Attributes["data-texto-ocultar"] = textoOcultar;
                boton.Attributes["aria-label"] = boton.Attributes["data-texto-mostrar"];
                boton.ToolTip = boton.Attributes["data-texto-mostrar"];
            }
        }

        protected void btnRegistrarse_Click(object sender, EventArgs e)
        {
            lblErrorReg.Text = string.Empty;

            string tokenGoogle = Request.Form["googleCredential"];

            if (!string.IsNullOrWhiteSpace(tokenGoogle))
            {
                RegisterAsyncTask(new PageAsyncTask(() => VerificarGoogleAsync(tokenGoogle)));
                return;
            }

            if (AltaGooglePendiente)
            {
                CompletarAltaGoogle();
                return;
            }

            string nombre = txtNombreReg.Text.Trim();
            string apellidos = txtApellidoReg.Text.Trim();
            string correo = txtCorreoReg.Text.Trim();
            string login = txtUserReg.Text.Trim();
            string contrasena = txtContrasenaReg1.Text;
            string confirmacion = txtContrasenaReg2.Text;

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "RegistroCamposObligatorios");
                return;
            }

            if (contrasena != confirmacion)
            {
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "RegistroContrasenasDistintas");
                return;
            }

            DatosPerfilUsuario datos = new DatosPerfilUsuario
            {
                Nombre = nombre,
                Apellidos = apellidos,
                Correo = correo
            };

            try
            {
                UsuarioService.RegistrarUsuario(login, contrasena, datos);
            }
            catch (DuplicateInstanceException)
            {
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "RegistroUsuarioDuplicado");
                return;
            }
            catch (ArgumentException)
            {
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "DatosInvalidos");
                return;
            }

            RedirigirTrasRegistro();
        }

        private async Task VerificarGoogleAsync(string token)
        {
            GoogleJsonWebSignature.Payload identidad;

            try
            {
                identidad = await IdentidadGoogle.VerificarAsync(Session, ClaveNonceGoogle, token);
            }
            catch (Exception ex) when (ex is InvalidJwtException ||
                                       ex is FormatException ||
                                       ex is JsonException)
            {
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "RegistroGoogleTokenInvalido");
                return;
            }
            catch (System.Net.Http.HttpRequestException)
            {
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "AccesoGoogleInvalido");
                return;
            }

            if (identidad == null)
            {
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "RegistroGoogleNoVerificado");
                return;
            }

            long? usuarioId = UsuarioService.EncontrarUsuarioPorGoogle(identidad.Subject);

            if (usuarioId.HasValue)
            {
                AbrirSesionGoogle(usuarioId.Value);
                return;
            }

            Session[ClaveAltaGoogle] = identidad;
            txtNombreReg.Text = identidad.GivenName ?? string.Empty;
            txtApellidoReg.Text = identidad.FamilyName ?? string.Empty;
            txtCorreoReg.Text = identidad.Email;
            txtCorreoReg.ReadOnly = true;
        }

        private void CompletarAltaGoogle()
        {
            var identidad = (GoogleJsonWebSignature.Payload)Session[ClaveAltaGoogle];

            if (!identidad.ExpirationTimeSeconds.HasValue ||
                identidad.ExpirationTimeSeconds.Value <= DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            {
                Session.Remove(ClaveAltaGoogle);
                txtCorreoReg.ReadOnly = false;
                txtCorreoReg.Text = string.Empty;
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "RegistroGoogleCaducado");
                return;
            }

            var datos = new DatosPerfilUsuario
            {
                Nombre = txtNombreReg.Text.Trim(),
                Apellidos = txtApellidoReg.Text.Trim(),
                Correo = identidad.Email
            };

            try
            {
                UsuarioService.RegistrarUsuarioGoogle(
                    identidad.Subject, txtUserReg.Text.Trim(), datos);
            }
            catch (DuplicateInstanceException)
            {
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "RegistroGoogleDuplicado");
                return;
            }
            catch (ArgumentException)
            {
                lblErrorReg.Text = (string)GetGlobalResourceObject("TextosWeb", "DatosInvalidos");
                return;
            }

            Session.Remove(ClaveAltaGoogle);
            RedirigirTrasRegistro();
        }

        private void RedirigirTrasRegistro()
        {
            Session["RegistroCorrecto"] = true;
            Response.Redirect(LinkAcceso.NavigateUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void AbrirSesionGoogle(long usuarioId)
        {
            Session.Remove(ClaveAltaGoogle);
            FormsAuthentication.RedirectFromLoginPage(
                usuarioId.ToString(CultureInfo.InvariantCulture), false);
        }
    }
}
