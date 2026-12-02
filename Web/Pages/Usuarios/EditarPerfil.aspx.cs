using System;
using System.Web.Security;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    public partial class EditarPerfil : System.Web.UI.Page
    {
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
                lblErrorDatos.Text = "Escribe al menos un dato para actualizar.";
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
                using (MarketplaceEntities contexto = new MarketplaceEntities())
                {
                    IUsuarioDao usuarioDao =
                        new UsuarioDaoEntityFramework { Context = contexto };

                    IUsuarioService servicio =
                        new UsuarioService(usuarioDao, contexto);

                    PerfilUsuario actual = servicio.ObtenerPerfil(usuarioId);

                    DatosPerfilUsuario datos = new DatosPerfilUsuario
                    {
                        Nombre = nombre.Length == 0 ? actual.Nombre : nombre,
                        Apellidos = apellidos.Length == 0 ? actual.Apellidos : apellidos,
                        Correo = correo.Length == 0 ? actual.Correo : correo,
                        Idioma = idioma.Length == 0 ? actual.Idioma : idioma,
                        Pais = pais.Length == 0 ? actual.Pais : pais
                    };

                    servicio.ActualizarPerfil(usuarioId, datos);
                }

                Session["MensajeCambioPerfil"] = "Los datos del perfil se han actualizado correctamente.";
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/MiPerfil.aspx"));
            }
            catch (InstanceNotFoundException)
            {
                FormsAuthentication.SignOut();
                Response.Redirect(ResolveUrl("~/Pages/Usuarios/Acceso.aspx"));
            }
            catch (ArgumentException)
            {
                lblErrorDatos.Text = "Revisa los datos y su longitud.";
            }
        }
    }
}
