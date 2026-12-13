using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Ninject;
using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class Editar : System.Web.UI.Page
    {
        [Inject]
        public IComentarioService comentarioService { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                ComentarioDto comentario = comentarioService.find(Convert.ToInt64(Request.Params.Get("comentarioId")));
                txtComent.Text = comentario.Texto;
            }
        }

        protected void BtnConfirmar_click(object sender, EventArgs e)
        {
            try
            {
                long userId = long.Parse(User.Identity.Name);
                long comentarioId = Convert.ToInt64(Request.Params.Get("comentarioId"));
                string nuevoTexto = txtComent.Text;
                comentarioService.UpdateComentario(userId, nuevoTexto, comentarioId);
                litConfirmado.Text = "El comentario ha sido editado";
            }
            catch (Exception ex)
            {
                litError.Text = "Error: " + ex.Message;
            }
        }
    }
}
