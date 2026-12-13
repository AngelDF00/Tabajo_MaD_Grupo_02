using Es.Udc.DotNet.ModelUtil.Dao;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using System.Collections.Generic;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO
{
    public interface IProductoDao : IGenericDao<Producto, long>
    {
        List<ProductoDto> FindByKeyword(string keyword);

    }
}
