using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class Editar : System.Web.UI.Page
    {
        [Inject]
        public IComentarioService comentarioService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            try
            {
                if (!ObtenerComentarioId(out long comentarioId))
                {
                    MostrarErrorCarga("EditarComentarioNoExiste");
                    return;
                }

                txtComent.Text = comentarioService.find(comentarioId).Texto;
            }
            catch (Exception ex) when (ex is InstanceNotFoundException || ex is KeyNotFoundException)
            {
                MostrarErrorCarga("EditarComentarioNoExiste");
            }
            catch (EntityException)
            {
                MostrarErrorCarga("EditarComentarioError");
            }
        }

        protected void BtnConfirmar_click(object sender, EventArgs e)
        {
            litError.Text = string.Empty;
            litConfirmado.Text = string.Empty;

            if (!long.TryParse(User.Identity.Name, out long usuarioId) || usuarioId <= 0)
            {
                MostrarErrorCarga("EditarComentarioSinPermiso");
                return;
            }

            if (!ObtenerComentarioId(out long comentarioId))
            {
                MostrarErrorCarga("EditarComentarioNoExiste");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtComent.Text))
            {
                litError.Text = Texto("ComentarioTextoObligatorio");
                return;
            }

            try
            {
                comentarioService.UpdateComentario(usuarioId, txtComent.Text, comentarioId);
                litConfirmado.Text = Texto("EditarComentarioExito");
            }
            catch (Exception ex) when (ex is InstanceNotFoundException || ex is KeyNotFoundException)
            {
                MostrarErrorCarga("EditarComentarioNoExiste");
            }
            catch (UnauthorizedAccessException)
            {
                MostrarErrorCarga("EditarComentarioSinPermiso");
            }
            catch (ComentarioEnRevisionException)
            {
                MostrarErrorCarga("EditarComentarioEnRevision");
            }
            catch (Exception)
            {
                litError.Text = Texto("EditarComentarioError");
            }
        }

        private bool ObtenerComentarioId(out long comentarioId)
        {
            return long.TryParse(Request.QueryString["comentarioId"], out comentarioId) && comentarioId > 0;
        }

        private void MostrarErrorCarga(string clave)
        {
            lblComent.Visible = false;
            txtComent.Visible = false;
            btnConfirmar.Visible = false;
            litError.Text = Texto(clave);
        }

        private string Texto(string clave)
        {
            return (string)GetGlobalResourceObject("TextosWeb", clave);
        }
    }
}
