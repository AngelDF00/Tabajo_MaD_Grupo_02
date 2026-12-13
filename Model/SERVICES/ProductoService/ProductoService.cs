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

        private readonly CacheBusquedasProductos cache;

        public ProductoService(IProductoDao productoDao, CacheBusquedasProductos cache)
        {
            this.productoDao = productoDao;
            this.cache = cache;
        }

        public Producto FindById(long productoId)
        {
            return productoDao.Find(productoId);
        }

        public Block<ProductoDto> FindProductosByKeyword(string keyword, int page, int count)
        {
            if (page < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(page));
            }

            if (count < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            string palabraClave = (keyword ?? string.Empty).Trim();
            return cache.ObtenerPagina(palabraClave, page, count, () => productoDao.FindByKeyword(palabraClave));
        }

        public IList<Producto> findAll()
        {
            return productoDao.GetAllElements();
        }
    }
}
