using System;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.DAO;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService
{
    public class ReporteService : IReporteService
    {
        private readonly IReporteDao reporteDao;
        private readonly IComentarioDao comentarioDao;

        public ReporteService(IReporteDao reporteDao, IComentarioDao comentarioDao)
        {
            this.reporteDao = reporteDao;
            this.comentarioDao = comentarioDao;
        }

        public long ReportarComentario(long autorId, long comentarioId, string motivo, int umbralRevision)
        {
            Comentario comentario = comentarioDao.Find(comentarioId);
            if (comentario == null)
            {
                throw new InstanceNotFoundException(comentarioId, typeof(Comentario).FullName);
            }

            if (comentario.AutorId == autorId)
            {
                throw new AutorreporteException();
            }

            if (reporteDao.Exists(comentarioId, autorId))
            {
                throw new ComentarioYaReportadoException(comentarioId, autorId);
            }

            if (comentario.EnRevision)
            {
                throw new InvalidOperationException("El comentario ya se encuentra en revisión.");
            }

            Reporte reporte = new Reporte()
            {
                ComentarioId = comentarioId,
                AutorId = autorId,
                Motivo = motivo,
                FechaCreacion = DateTime.UtcNow
            };

            reporteDao.Create(reporte);

            int totalReportes = reporteDao.CountByComentarioId(comentarioId);
            if (totalReportes >= umbralRevision && !comentario.EnRevision)
            {
                comentario.EnRevision = true;
                comentarioDao.Update(comentario);
            }

            return reporte.ReporteId;
        }
    }
}