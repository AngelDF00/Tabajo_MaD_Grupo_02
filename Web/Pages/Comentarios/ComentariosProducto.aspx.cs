using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Ninject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Web.UI;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class ComentariosProducto : Page
    {
        internal const string ClaveComentarioCreado = "Comentarios.ProductoCreado";
        private const int ComentariosPorPagina = 5;

        [Inject]
        public IComentarioService ComentarioService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!long.TryParse(Request.QueryString["productoId"], out long productoId) || productoId <= 0)
            {
                lblEstado.Visible = true;
                grvComentarios.Visible = false;
                return;
            }

            string idProducto = productoId.ToString(CultureInfo.InvariantCulture);
            lnkVolverProducto.NavigateUrl = "~/Pages/Productos/Detalle.aspx?productoId=" + idProducto;
            lnkVolverProducto.Visible = true;
            lnkAnadirComentario.NavigateUrl = "~/Pages/Comentarios/Nuevo.aspx?productoId=" + idProducto;
            lnkAnadirComentario.Visible = true;

            var comentarios = ComentarioService.FindComentariosByProducto(productoId, 1, ComentariosPorPagina);
            grvComentarios.DataSource = comentarios.items;
            grvComentarios.DataBind();

            if (Session[ClaveComentarioCreado] is long productoComentado && productoComentado == productoId)
            {
                Session.Remove(ClaveComentarioCreado);
                lblComentarioCreado.Visible = true;
            }
        }
    }
}
