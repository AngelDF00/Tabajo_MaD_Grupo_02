using System;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Productos
{
    public partial class Detalle : System.Web.UI.Page
    {
        [Inject]
        public IProductoService ProductoService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            long productoId;
            if (!long.TryParse(Request.QueryString["productoId"], out productoId) || productoId <= 0)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ProductoInvalido"));
                return;
            }

            try
            {
                Producto producto = ProductoService.FindById(productoId);

                lblNombreProducto.Text = Server.HtmlEncode(producto.Nombre);
                lblCategoria.Text = producto.Categoria != null
                    ? Server.HtmlEncode(producto.Categoria.Nombre)
                    : (string)GetGlobalResourceObject("TextosWeb", "ProductoSinCategoria");
                lblFechaAlta.Text = producto.FechaAlta.ToString("g");

                string loginVendedor = producto.Usuario != null
                    ? producto.Usuario.Login
                    : string.Format((string)GetGlobalResourceObject("TextosWeb", "ProductoVendedorAlternativo"), producto.VendedorId);

                lnkVendedor.Text = Server.HtmlEncode(loginVendedor);
                lnkVendedor.NavigateUrl = string.Format(
                    "~/Pages/Vendedores/Perfil.aspx?vendedorId={0}&productoId={1}",
                    producto.VendedorId,
                    producto.ProductoId);

                if (Comentarios.Nuevo.EsVendedorDelProducto(User, producto.VendedorId))
                {
                    lnkVerComentarios.Text = (string)GetGlobalResourceObject("TextosWeb", "VerComentarios");
                }

                lnkVerComentarios.NavigateUrl = string.Format(
                    "~/Pages/Comentarios/ComentariosProducto.aspx?productoId={0}",
                    producto.ProductoId);
            }
            catch (InstanceNotFoundException)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ProductoNoExiste"));
            }
            catch (Exception)
            {
                MostrarError((string)GetGlobalResourceObject("TextosWeb", "ProductoErrorCarga"));
            }
        }

        private void MostrarError(string mensaje)
        {
            pnlDetalleProducto.Visible = false;
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }
    }
}
