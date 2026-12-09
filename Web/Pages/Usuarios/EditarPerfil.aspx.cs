using System;
using System.Web.Security;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    public partial class EditarPerfil : System.Web.UI.Page
    {
        [Inject]
        public IUsuarioService UsuarioService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            Title = (string)GetGlobalResourceObject("TextosWeb", "EditarPerfilTituloPagina");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            lblErrorDatos.Text = string.Empty;

            string nombre = TxtNombre.Text.Trim();
            string apellidos = TxtApellidos.Text.Trim();
            string correo = TxtCorreo.Text.Trim();
            string idioma = TxtIdioma.Text.Trim();
            string pais = TxtPais.Text.Trim();

            if (nombre.Length == 0 &&
                apellidos.Length == 0 &&
                correo.Length == 0 &&
                idioma.Length == 0 &&
                pais.Length == 0)
            {
                lblErrorDatos.Text = (string)GetGlobalResourceObject("TextosWeb", "EditarPerfilSinCambios");
                return;
            }

            if (!long.TryParse(User.Identity.Name, out long usuarioId))
            {
                FormsAuthentication.SignOut();
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
                return;
            }

            try
            {
                PerfilUsuario actual = UsuarioService.ObtenerPerfil(usuarioId);

                DatosPerfilUsuario datos = new DatosPerfilUsuario
                {
                    Nombre = nombre.Length == 0 ? actual.Nombre : nombre,
                    Apellidos = apellidos.Length == 0 ? actual.Apellidos : apellidos,
                    Correo = correo.Length == 0 ? actual.Correo : correo,
                    Idioma = idioma.Length == 0 ? actual.Idioma : idioma,
                    Pais = pais.Length == 0 ? actual.Pais : pais
                };

                UsuarioService.ActualizarPerfil(usuarioId, datos);

                Session["MensajeCambioPerfil"] = (string)GetGlobalResourceObject("TextosWeb", "EditarPerfilCorrecto");
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/MiPerfil.aspx"));
            }
            catch (InstanceNotFoundException)
            {
                FormsAuthentication.SignOut();
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
            }
            catch (ArgumentException)
            {
                lblErrorDatos.Text = (string)GetGlobalResourceObject("TextosWeb", "DatosInvalidos");
            }
        }
    }
}
