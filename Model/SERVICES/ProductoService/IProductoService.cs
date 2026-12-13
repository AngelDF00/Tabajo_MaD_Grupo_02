using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService
{
    public interface IProductoService
    {
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        /// <exception cref="ArgumentOutOfRangeException">La página o el tamaño solicitado es menor que uno.</exception>
        Block<ProductoDto> FindProductosByKeyword(string keyword, int page, int count);

        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">El producto no existe.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        Producto FindById(long productoId);
    }
}
