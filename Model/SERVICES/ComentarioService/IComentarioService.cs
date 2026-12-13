using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using System.Collections.Generic;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService
{
    public interface IComentarioService
    {
        /// <exception cref="System.Data.Entity.Infrastructure.DbUpdateException">Los datos del comentario o de sus etiquetas incumplen una restricción de la base de datos.</exception>
        /// <exception cref="System.Data.Entity.Validation.DbEntityValidationException">El texto es nulo o el nombre de alguna etiqueta supera los 100 caracteres.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">El producto indicado no existe.</exception>
        /// <exception cref="Exceptions.ComentarioProductoPropioException">El autor es el vendedor del producto.</exception>
        long CreateComentario(long userId, long productoId, string texto, List<string> nombresEtiquetas);

        /// <exception cref="System.UnauthorizedAccessException">Se produce cuando el usuario no es el autor del comentario.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">El comentario no existe.</exception>
        /// <exception cref="System.Data.Entity.Infrastructure.DbUpdateException">No se puede borrar el comentario porque tiene reportes asociados.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InternalErrorException">El DAO no puede ejecutar el borrado en el estado actual.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        void DeleteComentario(long userId, long comentarioId);

        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">El DAO no encuentra el comentario.</exception>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">El DAO devuelve un comentario nulo.</exception>
        /// <exception cref="Exceptions.ComentarioEnRevisionException">Se produce cuando el comentario está en revisión.</exception>
        /// <exception cref="System.UnauthorizedAccessException">Se produce cuando el usuario no es el autor del comentario.</exception>
        /// <exception cref="System.Data.Entity.Infrastructure.DbUpdateException">Los cambios incumplen una restricción de la base de datos.</exception>
        /// <exception cref="System.Data.Entity.Validation.DbEntityValidationException">El texto nuevo es nulo o el nombre de alguna etiqueta supera los 100 caracteres.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        void UpdateComentario(long userId, string nuevoTexto, long comentarioId, List<string> nombresEtiquetas = null);

        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede consultar los comentarios del producto.</exception>
        Block<ComentarioDto> FindComentariosByProducto(long productoId, int page, int count);

        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">El DAO no encuentra el comentario.</exception>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">El DAO devuelve un comentario nulo.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede consultar el comentario.</exception>
        ComentarioDto find(long comentarioId);
    }
}
