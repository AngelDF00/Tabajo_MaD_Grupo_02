using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Web.Security;
using System.Web.UI;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Google.Apis.Auth;
using Newtonsoft.Json;
using PaginaMaestra = Es.Udc.DotNet.PracticaMAD.Web.Site;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    public partial class Acceso : System.Web.UI.Page
    {
        [Inject]
        public IUsuarioService UsuarioService { get; set; }

        private const string ClaveNonceGoogle = "Acceso.GoogleNonce";
        private const string ClaveFormulario = "Acceso.ClaveFormulario";

        protected string GoogleClientId => IdentidadGoogle.ClientId;

        protected string ObtenerNonceGoogle() =>
            IdentidadGoogle.ObtenerNonce(Session, ClaveNonceGoogle);

        protected override void OnInit(EventArgs e)
        {
            if (Session[ClaveFormulario] == null)
                Session[ClaveFormulario] = Guid.NewGuid().ToString("N");

            ViewStateUserKey = (string)Session[ClaveFormulario];
            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Title = (string)GetGlobalResourceObject("TextosWeb", "AccesoTituloPagina");
            btnVerContrasena.Attributes["data-texto-mostrar"] = (string)GetGlobalResourceObject("TextosWeb", "VerContrasena");
            btnVerContrasena.Attributes["data-texto-ocultar"] = (string)GetGlobalResourceObject("TextosWeb", "OcultarContrasena");
            btnVerContrasena.Attributes["aria-label"] = btnVerContrasena.Attributes["data-texto-mostrar"];
            btnVerContrasena.ToolTip = btnVerContrasena.Attributes["data-texto-mostrar"];

            HyperLink1.NavigateUrl = PaginaMaestra.ConservarDestino(ResolveUrl("~/Pages/Usuarios/Registro.aspx"),
                Request.QueryString["ReturnUrl"]);

            if (!IsPostBack && Session["RegistroCorrecto"] != null)
            {
                Session.Remove("RegistroCorrecto");
                lblReg.Text = (string)GetGlobalResourceObject("TextosWeb", "AccesoRegistroCorrecto");
            }
        }

        protected void CheckBox1_CheckedChanged(object sender, System.EventArgs e)
        {

        }

        protected void txtLogin_TextChanged(object sender, System.EventArgs e)
        {

        }

        protected void btnAcceder_Click(object sender, System.EventArgs e)
        {
            lblReg.Text = string.Empty;
            lblError.Text = string.Empty;

            string tokenGoogle = Request.Form["googleCredential"];
            if (!string.IsNullOrWhiteSpace(tokenGoogle))
            {
                RegisterAsyncTask(new PageAsyncTask(() => AccederConGoogleAsync(tokenGoogle)));
                return;
            }

            string login = txtLogin.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                lblError.Text = (string)GetGlobalResourceObject("TextosWeb", "AccesoCamposObligatorios");
                return;
            }

            long? usuarioId;

            try
            {
                usuarioId = UsuarioService.Autenticar(login, contrasena);
            }
            catch (ArgumentException)
            {
                lblError.Text = (string)GetGlobalResourceObject("TextosWeb", "AccesoCredencialesInvalidas");
                return;
            }

            if (!usuarioId.HasValue)
            {
                lblError.Text = (string)GetGlobalResourceObject("TextosWeb", "AccesoCredencialesInvalidas");
                return;
            }

            AbrirSesion(usuarioId.Value);
        }

        private async Task AccederConGoogleAsync(string token)
        {
            GoogleJsonWebSignature.Payload identidad;
            try
            {
                identidad = await IdentidadGoogle.VerificarAsync(Session, ClaveNonceGoogle, token);
            }
            catch (Exception ex) when (ex is InvalidJwtException || ex is FormatException ||
                                       ex is JsonException || ex is System.Net.Http.HttpRequestException)
            {
                identidad = null;
            }

            if (identidad == null)
            {
                lblError.Text = (string)GetGlobalResourceObject("TextosWeb", "AccesoGoogleInvalido");
                return;
            }

            long? usuarioId = UsuarioService.EncontrarUsuarioPorGoogle(identidad.Subject);
            if (!usuarioId.HasValue)
            {
                lblError.Text = (string)GetGlobalResourceObject("TextosWeb", "AccesoGoogleSinCuenta");
                return;
            }

            AbrirSesion(usuarioId.Value);
        }

        private void AbrirSesion(long usuarioId)
        {
            FormsAuthentication.RedirectFromLoginPage(
                usuarioId.ToString(CultureInfo.InvariantCulture), Recuerdame.Checked);
        }

    }
}
