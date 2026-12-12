using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService
{
    public interface IEtiquetaService
    {
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        IDictionary<string, int> ObtenerNubeEtiquetas();
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        List<Etiqueta> ObtenerEtiquetasPorComentario(long comentarioId);
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        List<Etiqueta> ObtenerEtiquetasPorProducto(long productoId);
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        Block<Comentario> ObtenerComentariosPorEtiqueta(string nombreEtiqueta, int page, int count);
    }
}