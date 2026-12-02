using System;
using System.Web.Security;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    public partial class MiPerfil : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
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
                using (MarketplaceEntities contexto = new MarketplaceEntities())
                {
                    IUsuarioDao usuarioDao =
                        new UsuarioDaoEntityFramework { Context = contexto };

                    IUsuarioService servicio =
                        new UsuarioService(usuarioDao, contexto);

                    PerfilUsuario perfil = servicio.ObtenerPerfil(usuarioId);

                    lblLogin.Text = Server.HtmlEncode(perfil.Login);
                    lblNombre.Text = Server.HtmlEncode(perfil.Nombre);
                    lblApellidos.Text = Server.HtmlEncode(perfil.Apellidos);
                    lblCorreo.Text = Server.HtmlEncode(perfil.Correo);
                    lblIdioma.Text = Server.HtmlEncode(perfil.Idioma ?? "No indicado");
                    lblPais.Text = Server.HtmlEncode(perfil.Pais ?? "No indicado");
                }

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
