using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Ninject;
using System;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class ComentariosProducto : Page
    {
        internal const string ClaveComentarioCreado = "Comentarios.ProductoCreado";
        private const int PAGE_SIZE = 3;

        [Inject]
        public IComentarioService ComentarioService { get; set; }

        [Inject]
        public IProductoService ProductoService { get; set; }
        [Inject]
        public IEtiquetaService etiquetaService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!ObtenerProductoId(out long productoId))
            {
                lblEstado.Visible = true;
                rptComentarios.Visible = false;
                pnlPaginacion.Visible = false;
                return;
            }

            CargarEtiquetas(productoId);

            if (IsPostBack)
            {
                return;
            }

            Producto producto;
            try
            {
                producto = ProductoService.FindById(productoId);
            }
            catch (InstanceNotFoundException)
            {
                lblEstado.Visible = true;
                return;
            }

            string idProducto = productoId.ToString(CultureInfo.InvariantCulture);
            lnkVolverProducto.NavigateUrl = "~/Pages/Productos/Detalle.aspx?productoId=" + idProducto;
            lnkVolverProducto.Visible = true;
            lnkAnadirComentario.NavigateUrl = "~/Pages/Comentarios/Nuevo.aspx?productoId=" + idProducto;
            lnkAnadirComentario.Visible = !Nuevo.EsVendedorDelProducto(User, producto.VendedorId);

            CargarComentarios(productoId, 1);

            if (Session[ClaveComentarioCreado] is long productoComentado && productoComentado == productoId)
            {
                Session.Remove(ClaveComentarioCreado);
                lblComentarioCreado.Visible = true;
            }
        }

        protected void CambiarPagina(object sender, CommandEventArgs e)
        {
            if (!ObtenerProductoId(out long productoId) || !(ViewState["page"] is int actual))
            {
                return;
            }

            if (Equals(e.CommandArgument, "-1") && actual > 1)
            {
                CargarComentarios(productoId, actual - 1);
            }
            else if (Equals(e.CommandArgument, "1") && ViewState["existMoreItems"] is true)
            {
                CargarComentarios(productoId, actual + 1);
            }
        }

        private void CargarComentarios(long productoId, int pagina)
        {
            Block<ComentarioDto> bloque =
                ComentarioService.FindComentariosByProducto(productoId, pagina, PAGE_SIZE);
            if (pagina > 1 && bloque.items.Count == 0)
            {
                pagina = 1;
                bloque = ComentarioService.FindComentariosByProducto(productoId, pagina, PAGE_SIZE);
            }

            bool hayComentarios = bloque.items.Count > 0;
            lblSinComentarios.Visible = !hayComentarios;
            rptComentarios.DataSource = bloque.items;
            rptComentarios.DataBind();

            ViewState["page"] = pagina;
            ViewState["existMoreItems"] = bloque.existMoreItems;

            pnlPaginacion.Visible = hayComentarios;
            btnLeft.Visible = pagina > 1;
            btnRight.Visible = bloque.existMoreItems;
            litPage.Text = string.Format((string)GetGlobalResourceObject("TextosWeb", "BuscarPagina"), pagina);
        }

        private bool ObtenerProductoId(out long productoId)
        {
            return long.TryParse(Request.QueryString["productoId"], out productoId) && productoId > 0;
        }

        protected bool PuedeEditarComentario(object autorId, bool enRevision)
        {
            if (!Request.IsAuthenticated ||
                !long.TryParse(User.Identity.Name, out long usuarioId))
            {
                return false;
            }

            return Convert.ToInt64(autorId) == usuarioId && !enRevision;
        }

        protected bool PuedeReportarComentario(object autorId, object enRevision)
        {
            if (enRevision != null && Convert.ToBoolean(enRevision))
            {
                return false;
            }

            if (Request.IsAuthenticated &&
                autorId != null &&
                long.TryParse(User.Identity.Name, out long usuarioId) &&
                Convert.ToInt64(autorId) == usuarioId)
            {
                return false;
            }

            return true;
        }

        protected void EliminarComentario(object sender, CommandEventArgs e)
        {
            if (!ObtenerProductoId(out long productoId) ||
                !long.TryParse(User.Identity.Name, out long usuarioId) ||
                !long.TryParse(Convert.ToString(e.CommandArgument), out long comentarioId))
            {
                return;
            }

            try
            {
                ComentarioService.DeleteComentario(usuarioId, comentarioId);

                int paginaActual = ViewState["page"] is int pagina ? pagina : 1;
                CargarComentarios(productoId, paginaActual);
                CargarEtiquetas(productoId);
                MostrarResultadoBorrado("ComentarioEliminado", true);
            }
            catch (UnauthorizedAccessException)
            {
                MostrarResultadoBorrado("ComentarioEliminarSinPermiso");
            }
            catch (InstanceNotFoundException)
            {
                MostrarResultadoBorrado("EditarComentarioNoExiste");
            }
            catch (Exception ex) when (ex is DbUpdateException || ex is EntityException || ex is InternalErrorException)
            {
                MostrarResultadoBorrado("ComentarioEliminarError");
            }

            actualizarComentarios.Update();
        }

        private void CargarEtiquetas(long productoId)
        {
            if (Request.QueryString["verEtiquetas"] != "1" || etiquetaService == null)
            {
                return;
            }

            var etiquetasProducto = etiquetaService.ObtenerEtiquetasPorProducto(productoId);
            rptEtiquetasProducto.DataSource = etiquetasProducto;
            rptEtiquetasProducto.DataBind();
            pnlEtiquetasProducto.Visible = etiquetasProducto != null && etiquetasProducto.Count > 0;
        }

        private void MostrarResultadoBorrado(string clave, bool exito = false)
        {
            lblBorrado.Text = Server.HtmlEncode((string)GetGlobalResourceObject("TextosWeb", clave));
            lblBorrado.ForeColor = exito ? Color.Green : Color.Red;
            lblBorrado.Visible = true;
        }
    }
}