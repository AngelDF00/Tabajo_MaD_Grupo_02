using Es.Udc.DotNet.ModelUtil.Dao;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;

using System.Collections.Generic;
using System.Linq;

namespace Es.Udc.DotNet.PracticaMAD.Model.DAO
{
    public class ProductoDaoEntityFramework: GenericDaoEntityFramework<Producto, long>, IProductoDao
    {
        public List<ProductoDto> FindByKeyword(string keyword)
        {
            return Context.Set<Producto>()
                .Where(producto => producto.Nombre.Contains(keyword))
                .OrderByDescending(producto => producto.FechaAlta)
                .ThenByDescending(producto => producto.ProductoId)
                .Select(producto => new ProductoDto
                {
                    ProductoId = producto.ProductoId,
                    Nombre = producto.Nombre,
                    CategoriaNombre = producto.Categoria.Nombre,
                    FechaAlta = producto.FechaAlta,
                    VendedorId = producto.VendedorId,
                    SeudonimoVendedor = producto.Usuario.Login,
                    TieneComentarios = producto.Comentario.Any(),
                    TieneEtiquetas = producto.Comentario.Any(comentario => comentario.Etiqueta.Any())
                })
                .ToList();
        }
    }
}
