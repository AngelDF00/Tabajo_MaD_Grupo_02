using System;
using System.Web.UI.WebControls;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    public partial class Registro : System.Web.UI.Page
    {
        [Inject]
        public IUsuarioService UsuarioService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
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

            Session["RegistroCorrecto"] = true;
            Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
        }

    }
}
