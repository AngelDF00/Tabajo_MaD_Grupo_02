using System;
using System.Globalization;
using System.Web.Security;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    public partial class Acceso : System.Web.UI.Page
    {
        [Inject]
        public IUsuarioService UsuarioService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            Title = (string)GetGlobalResourceObject("TextosWeb", "AccesoTituloPagina");
            btnVerContrasena.Attributes["data-texto-mostrar"] = (string)GetGlobalResourceObject("TextosWeb", "VerContrasena");
            btnVerContrasena.Attributes["data-texto-ocultar"] = (string)GetGlobalResourceObject("TextosWeb", "OcultarContrasena");
            btnVerContrasena.Attributes["aria-label"] = btnVerContrasena.Attributes["data-texto-mostrar"];
            btnVerContrasena.ToolTip = btnVerContrasena.Attributes["data-texto-mostrar"];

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

            FormsAuthentication.RedirectFromLoginPage(
                usuarioId.Value.ToString(CultureInfo.InvariantCulture),
                Recuerdame.Checked);
        }

    }
}
