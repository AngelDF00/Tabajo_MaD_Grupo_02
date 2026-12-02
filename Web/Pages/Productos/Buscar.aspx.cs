using Es.Udc.DotNet.PracticaMAD.Model.DAO;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Ninject;
using System;
using System.Collections.Generic;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Productos
{
    public partial class Buscar : System.Web.UI.Page
    {
        [Inject]
        IProductoService productoService;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                grvProductos.DataSource = null;
                grvProductos.DataBind();
            }
        }
        protected void txtBuscar_TextChanged(object sender, System.EventArgs e)
        {

        }

        protected void grvProductos_SelectedIndexChanged(object sender, System.EventArgs e)
        {

        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            IProductoDao productoDao = new ProductoDaoEntityFramework();
            productoService = new ProductoService(productoDao);

            string keyword = txtBuscar.Text;

            List<Producto> productos = (List<Producto>)productoService.FindProductosByKeyword(keyword, 0, 2).items;

            grvProductos.DataSource = productos;
            grvProductos.DataBind();
        }

        protected void grvProductos_SelectedIndexChanged1(object sender, EventArgs e)
        {

        }
    }
}
