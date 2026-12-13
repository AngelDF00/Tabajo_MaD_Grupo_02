using Es.Udc.DotNet.PracticaMAD.Model.DAO;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.EtiquetaDao;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using System;
using System.Collections.Generic;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService
{
    public class ComentarioService : IComentarioService
    {
        private readonly IComentarioDao comentarioDao;
        private readonly IEtiquetaDao etiquetaDao;
        private readonly IProductoDao productoDao;

        private readonly CacheBusquedasProductos cache;

        public ComentarioService(IComentarioDao comentarioDao, IEtiquetaDao etiquetaDao,
            IProductoDao productoDao, CacheBusquedasProductos cache)
        {
            this.comentarioDao = comentarioDao;
            this.etiquetaDao = etiquetaDao;
            this.productoDao = productoDao;
            this.cache = cache;
        }

        public long CreateComentario(long userId, long productoId, string texto, List<string> nombresEtiquetas)
        {
            Producto producto = productoDao.Find(productoId);
            if (producto.VendedorId == userId)
            {
                throw new ComentarioProductoPropioException();
            }

            Comentario comentario = new Comentario()
            {
                ProductoId = productoId,
                AutorId = userId,
                Texto = texto,
                FechaCreacion = DateTime.UtcNow,
                EnRevision = false
            };

            comentarioDao.Create(comentario);

            if (nombresEtiquetas != null && nombresEtiquetas.Count > 0)
            {
                SincronizarEtiquetasComentario(comentario, nombresEtiquetas);
                comentarioDao.Update(comentario);
            }

            cache.InvalidarProducto(productoId);
            return comentario.ComentarioId;
        }

        public void DeleteComentario(long userId, long comentarioId)
        {
            Comentario comentario = comentarioDao.Find(comentarioId);

            if (comentario.AutorId != userId)
            {
                throw new UnauthorizedAccessException("ComentarioService.DeleteComentario.PermissionException");
            }

            long productoId = comentario.ProductoId;
            comentarioDao.Remove(comentarioId);
            cache.InvalidarProducto(productoId);
        }

        public void UpdateComentario(long userId, string nuevoTexto, long comentarioId, List<string> nombresEtiquetas = null)
        {


            //Accedemos a base de datos para saber el autorId del comentario en BD es el del usuario  por seguridad y demas operaciones
            Comentario comentario = comentarioDao.Find(comentarioId);

            if (comentario == null)
            {
                throw new KeyNotFoundException("ComentarioService.UpdateComentario.KeyNotFoundException");
            }

            if (comentario.EnRevision)
            {
                throw new ComentarioEnRevisionException(comentario.ComentarioId, "ComentarioService.UpdateComentario.ComentarioEnRevisionException");
            }

            if (comentario.AutorId != userId)
            {
                throw new UnauthorizedAccessException("ComentarioService.UpdateComentario.PermissionException");
            }

            comentario.Texto = nuevoTexto;

            if (nombresEtiquetas != null)
            {
                SincronizarEtiquetasComentario(comentario, nombresEtiquetas);
            }

            comentarioDao.Update(comentario);
            if (nombresEtiquetas != null)
            {
                cache.InvalidarProducto(comentario.ProductoId);
            }
        }

        public Block<ComentarioDto> FindComentariosByProducto(long productoId, int page, int count)
        {
            int startIndex = (page - 1) * count;
            List<Comentario> items = comentarioDao.FindByProductoIdOrderByFechaCreacionDesc(productoId, startIndex, count + 1);
            bool existMoreItems = items.Count > count;
            if (existMoreItems)
            {
                items.RemoveAt(count);
            }

            List<ComentarioDto> itemsDto = new List<ComentarioDto>();
            foreach (var item in items)
            {
                itemsDto.Add(new ComentarioDto
                {
                    ComentarioId = item.ComentarioId,
                    NombreAutor = item.Usuario.Login,
                    AutorId = item.AutorId,
                    FechaCreacion = item.FechaCreacion,
                    Texto = item.Texto,
                    enRevision = item.EnRevision
                });
            }

            return new Block<ComentarioDto>(existMoreItems, itemsDto);
        }

        private void SincronizarEtiquetasComentario(Comentario comentario, List<string> nombresEtiquetas)
        {
            if (etiquetaDao == null || nombresEtiquetas == null)
            {
                return;
            }

            comentario.Etiqueta.Clear();

            HashSet<string> nombresNormalizados = new HashSet<string>();
            foreach (string nombre in nombresEtiquetas)
            {
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    continue;
                }

                nombresNormalizados.Add(nombre.Trim().ToLower());
            }

            foreach (string nombreLimpio in nombresNormalizados)
            {
                Etiqueta etiqueta = etiquetaDao.FindByName(nombreLimpio);

                if (etiqueta == null)
                {
                    etiqueta = new Etiqueta() { Nombre = nombreLimpio };
                    etiquetaDao.Create(etiqueta);
                }

                comentario.Etiqueta.Add(etiqueta);
            }
        }

        public ComentarioDto find(long comentarioId)
        {
            Comentario comentario = comentarioDao.Find(comentarioId);
            if (comentario == null)
            {
                throw new KeyNotFoundException("ComentarioService.find.KeyNotFoundException");
            }
            return new ComentarioDto
            {
                ComentarioId = comentario.ComentarioId,
                NombreAutor = comentario.Usuario.Login,
                AutorId = comentario.AutorId,
                FechaCreacion = comentario.FechaCreacion,
                Texto = comentario.Texto,
                enRevision = comentario.EnRevision
            };
        }
    }
}