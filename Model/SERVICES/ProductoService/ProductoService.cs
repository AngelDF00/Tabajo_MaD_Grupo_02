using Es.Udc.DotNet.PracticaMAD.Model.DAO;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using System;
using System.Collections.Generic;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoDao productoDao;

        public ProductoService(IProductoDao productoDao)
        {
            this.productoDao = productoDao;
        }

        public Producto FindById(long productoId)
        {
            return productoDao.Find(productoId);
        }

        public Block<ProductoDto> FindProductosByKeyword(
            String keyword,
            int page,
            int count)
        {
            int startIndex = (page - 1) * count;
            IList<Producto> productos =
                productoDao.FindByKeyword(keyword, startIndex, count + 1);

            bool existMoreItems = productos.Count > count;

            if (existMoreItems)
            {
                productos.RemoveAt(count);
            }

            IList<ProductoDto> productosDto = new List<ProductoDto>();

            foreach (Producto producto in productos)
            {
                productosDto.Add(new ProductoDto
                {
                    ProductoId = producto.ProductoId,
                    Nombre = producto.Nombre,
                    CategoriaNombre = producto.Categoria == null
                        ? null
                        : producto.Categoria.Nombre,
                    FechaAlta = producto.FechaAlta,
                    VendedorId = producto.VendedorId,
                    SeudonimoVendedor = producto.Usuario == null
                        ? null
                        : producto.Usuario.Login,
                    TieneComentarios = producto.Comentario != null && producto.Comentario.Count > 0
                });
            }

            return new Block<ProductoDto>(existMoreItems, productosDto);
        }

        public IList<Producto> findAll()
        {
            return productoDao.GetAllElements();
        }
    }
}
