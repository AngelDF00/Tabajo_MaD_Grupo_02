using Es.Udc.DotNet.PracticaMAD.Model.DAO;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Ninject;
using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Productos
{
    public partial class Buscar : System.Web.UI.Page
    {
        [Inject]
        public IProductoService productoService { get; set; }
        [Inject]
        public IEtiquetaService etiquetaService { get; set; }

        public const int PAGE_SIZE = 3;

        protected bool EsVendedorDelProducto(long vendedorId)
        {
            return Comentarios.Nuevo.EsVendedorDelProducto(User, vendedorId);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                grvProductos.DataSource = null;
                grvProductos.DataBind();
                ViewState["page"] = 1;
                ViewState["existMoreItems"] = false;
            }
        }

        protected override void OnPreRender(EventArgs e)
        {
            bool busquedaRealizada = ViewState["keyword"] is string;
            bool hayResultados = grvProductos.Rows.Count > 0;

            lblSinResultados.Visible = busquedaRealizada && !hayResultados;
            btnLeft.Visible = hayResultados && (int)ViewState["page"] > 1;
            btnRight.Visible = hayResultados && (bool)ViewState["existMoreItems"];
            litPage.Visible = hayResultados;
            litPage.Text = string.Format((string)GetGlobalResourceObject("TextosWeb", "BuscarPagina"), ViewState["page"]);

            base.OnPreRender(e);
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            ViewState["page"] = 1;
            int page = 1;
            ViewState["keyword"] = txtBuscar.Text.Trim();

            Block<ProductoDto> pageBlock =
                productoService.FindProductosByKeyword(
                    (string)ViewState["keyword"],
                    page,
                    PAGE_SIZE);

            ViewState["existMoreItems"] = pageBlock.existMoreItems;

            grvProductos.DataSource = pageBlock.items;
            grvProductos.DataBind();
        }

        protected void btnLeft_click(object sender, EventArgs e)
        {
            if ((int)ViewState["page"] > 1)
            {
                ViewState["page"] = (int)ViewState["page"] - 1;

                Block<ProductoDto> pageBlock =
                productoService.FindProductosByKeyword(
                    (string)ViewState["keyword"],
                    (int)ViewState["page"],
                    PAGE_SIZE);

                ViewState["existMoreItems"] = pageBlock.existMoreItems;

                grvProductos.DataSource = (List<ProductoDto>)pageBlock.items;
                grvProductos.DataBind();
            }
        }

        protected void btnRight_click(object sender, EventArgs e)
        {
            if ((bool)ViewState["existMoreItems"])
            {
                ViewState["page"] = (int)ViewState["page"] + 1;

                Block<ProductoDto> pageBlock =
                productoService.FindProductosByKeyword(
                    (string)ViewState["keyword"],
                    (int)ViewState["page"],
                    PAGE_SIZE);

                ViewState["existMoreItems"] = pageBlock.existMoreItems;

                grvProductos.DataSource = (List<ProductoDto>)pageBlock.items;
                grvProductos.DataBind();
            }
        }

        protected bool ProductoTieneEtiquetas(object productoIdObj)
        {
            if (etiquetaService == null || productoIdObj == null)
            {
                return false;
            }

            long productoId = Convert.ToInt64(productoIdObj);
            var etiquetas = etiquetaService.ObtenerEtiquetasPorProducto(productoId);
            return etiquetas != null && etiquetas.Count > 0;
        }
    }
}
