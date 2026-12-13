using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Ninject;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class ComentariosProducto : Page
    {
        internal const string ClaveComentarioCreado = "Comentarios.ProductoCreado";
        private const int PAGE_SIZE = 3;

        [Inject]
        public IComentarioService ComentarioService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!long.TryParse(Request.QueryString["productoId"], out long productoId) || productoId <= 0)
            {
                /*lblEstado.Visible = true;
                grvComentarios.Visible = false;*/
                return;
            }

            if (!IsPostBack)
            {
                ViewState["page"] = 1;

                int page = 1;

                lnkVolverProducto.NavigateUrl = "~/Pages/Productos/Detalle.aspx?productoId=" + productoId.ToString(CultureInfo.InvariantCulture);
                lnkVolverProducto.Visible = true;
                lnkAnadirComentario.NavigateUrl = "~/Pages/Comentarios/Nuevo.aspx?productoId=" + productoId.ToString(CultureInfo.InvariantCulture);
                lnkAnadirComentario.Visible = true;

                var comentarios = ComentarioService.FindComentariosByProducto(productoId, page, PAGE_SIZE);
                grvComentarios.DataSource = comentarios.items;
                grvComentarios.DataBind();

                ViewState["existMoreItems"] = comentarios.existMoreItems;

                if (Session[ClaveComentarioCreado] is long productoComentado && productoComentado == productoId)
                {
                    Session.Remove(ClaveComentarioCreado);
                    lblComentarioCreado.Visible = true;
                }
            }
        }

        protected override void OnPreRender(EventArgs e)
        {

            btnRight.Visible = (bool)ViewState["existMoreItems"];
            btnLeft.Visible = (int)ViewState["page"] > 1;
            litPage.Text = string.Format((string)GetGlobalResourceObject("TextosWeb", "BuscarPagina"), ViewState["page"]);

            base.OnPreRender(e);
        }

        protected void btnLeft_click(object sender, EventArgs e)
        {
            if ((int)ViewState["page"] > 1)
            {
                ViewState["page"] = (int)ViewState["page"] - 1;
                long productoId = long.Parse(Request.QueryString["productoId"]);

                Block<ComentarioDto> pageBlock =
                    ComentarioService.FindComentariosByProducto(
                        productoId,
                        (int)ViewState["page"],
                        PAGE_SIZE);

                ViewState["existMoreItems"] = pageBlock.existMoreItems;

                grvComentarios.DataSource = (List<ComentarioDto>)pageBlock.items;
                grvComentarios.DataBind();
            }
        }

        protected void btnRight_click(object sender, EventArgs e)
        {
            if ((bool)ViewState["existMoreItems"])
            {
                ViewState["page"] = (int)ViewState["page"] + 1;
                long productoId = long.Parse(Request.QueryString["productoId"]);

                Block<ComentarioDto> pageBlock =
                    ComentarioService.FindComentariosByProducto(
                        productoId,
                        (int)ViewState["page"],
                        PAGE_SIZE);

                ViewState["existMoreItems"] = pageBlock.existMoreItems;

                grvComentarios.DataSource = (List<ComentarioDto>)pageBlock.items;
                grvComentarios.DataBind();
            }
        }

        protected bool PuedeEditarComentario(object autorId)
        {
            if (!Request.IsAuthenticated ||
                !long.TryParse(User.Identity.Name, out long usuarioId))
            {
                return false;
            }

            return Convert.ToInt64(autorId) == usuarioId;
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
    }
}