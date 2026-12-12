using System;
using System.Web.Security;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    public partial class MiPerfil : System.Web.UI.Page
    {
        [Inject]
        public IUsuarioService UsuarioService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            Title = (string)GetGlobalResourceObject("TextosWeb", "PerfilTituloPagina");

            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            if (IsPostBack)
                return;

            if (!long.TryParse(User.Identity.Name, out long usuarioId))
            {
                FormsAuthentication.SignOut();
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
                return;
            }

            try
            {
                PerfilUsuario perfil = UsuarioService.ObtenerPerfil(usuarioId);

                enlaceCambiarContrasena.Visible = perfil.TieneContrasenaLocal;
                lblLogin.Text = Server.HtmlEncode(perfil.Login);
                lblNombre.Text = Server.HtmlEncode(perfil.Nombre);
                lblApellidos.Text = Server.HtmlEncode(perfil.Apellidos);
                lblCorreo.Text = Server.HtmlEncode(perfil.Correo);
                lblIdioma.Text = Server.HtmlEncode(perfil.Idioma ?? (string)GetGlobalResourceObject("TextosWeb", "PerfilNoIndicado"));
                lblPais.Text = Server.HtmlEncode(perfil.Pais ?? (string)GetGlobalResourceObject("TextosWeb", "PerfilNoIndicado"));

                if (Session["MensajeCambioPerfil"] is string mensaje)
                {
                    lblCambioExitoso.Text = Server.HtmlEncode(mensaje);
                    Session.Remove("MensajeCambioPerfil");
                }
            }
            catch (InstanceNotFoundException)
            {
                FormsAuthentication.SignOut();
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
