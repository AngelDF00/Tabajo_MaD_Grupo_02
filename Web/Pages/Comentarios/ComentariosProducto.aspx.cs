using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Ninject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class ComentariosProducto : System.Web.UI.Page
    {
        [Inject]
        public IComentarioService comentarioService { get; set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            long productoId;

            if (!long.TryParse(Request.QueryString["productoId"], out productoId)
                || productoId <= 0)
            {
                lblEstado.Text = "Indica un identificador de producto válido.";
                return;
            }

            Block<ComentarioDto> resultado =
                   comentarioService.FindComentariosByProducto(productoId, 1, 5);

            grvComentarios.DataSource = resultado.items;

            grvComentarios.DataBind();

            if (resultado.items.Count == 0)
            {
                lblEstado.Text = "Este producto no tiene comentarios.";
            }
        }
    }
}