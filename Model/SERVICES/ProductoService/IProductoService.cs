using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService
{
    public interface IProductoService
    {
        Block<ProductoDto> FindProductosByKeyword(string keyword, int page, int count);

        Producto FindById(long productoId);
    }
}
