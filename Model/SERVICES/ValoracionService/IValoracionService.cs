using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Es.Udc.DotNet.PracticaMAD.Model.Entities;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService
{
    public interface IValoracionService
    {
        /// <exception cref="ArgumentException">El voto no está entre 1 y 5.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">El DAO no encuentra el producto o el usuario autor.</exception>
        /// <exception cref="KeyNotFoundException">El DAO devuelve un producto o un usuario autor nulo.</exception>
        /// <exception cref="Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions.AutovaloracionException">El usuario intenta valorar uno de sus propios productos.</exception>
        /// <exception cref="InvalidOperationException">El usuario ya ha valorado el producto.</exception>
        /// <exception cref="System.Data.Entity.Infrastructure.DbUpdateException">Los datos de la valoración incumplen una restricción de la base de datos.</exception>
        /// <exception cref="System.Data.Entity.Validation.DbEntityValidationException">El comentario supera los 1000 caracteres.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        long ValorarVendedor(long autorId, long productoId, int voto, string comentario);

        /// <exception cref="ArgumentOutOfRangeException">La página o el tamaño de página son menores que 1.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        Block<Valoracion> ObtenerValoracionesVendedor(long vendedorId, int page, int count);

        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        int ObtenerTotalValoracionesVendedor(long vendedorId);

        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        double? ObtenerMediaValoracionesVendedor(long vendedorId);
    }
}