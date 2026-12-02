using Es.Udc.DotNet.PracticaMAD.Model.DAO;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Ninject;
using System;
using System.Collections.Generic;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Productos
{
    public partial class Buscar : System.Web.UI.Page
    {
        [Inject]
        public IProductoService productoService { get; set; }

        public const int PAGE_SIZE = 2;

        private int page = 1;

        private Boolean existMoreItems;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                grvProductos.DataSource = null;
                grvProductos.DataBind();
            }

            litPage.Text = "Pagina: " + page + " " + existMoreItems;
        }
        protected void txtBuscar_TextChanged(object sender, System.EventArgs e)
        {

        }

        protected void grvProductos_SelectedIndexChanged(object sender, System.EventArgs e)
        {

        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            page = 1;

            Block<Producto> pageBlock = productoService.FindProductosByKeyword(txtBuscar.Text, page, PAGE_SIZE);
            existMoreItems = pageBlock.existMoreItems;

            grvProductos.DataSource = pageBlock.items;
            grvProductos.DataBind();
        }

        protected void btnLeft_click(object sender, EventArgs e)
        {  
            if (page > 1)
            {
                page -= 1;

                grvProductos.DataSource = (List<Producto>)productoService.FindProductosByKeyword(txtBuscar.Text, page, PAGE_SIZE).items;
                grvProductos.DataBind();
            }
        }

        protected void btnRight_click(object sender, EventArgs e)
        {
            if (existMoreItems)
            {
                page += 1;

                grvProductos.DataSource = (List<Producto>)productoService.FindProductosByKeyword(txtBuscar.Text, page, PAGE_SIZE).items;
                grvProductos.DataBind();
            }
        }


        protected void grvProductos_SelectedIndexChanged1(object sender, EventArgs e)
        {

        }
    }
}
