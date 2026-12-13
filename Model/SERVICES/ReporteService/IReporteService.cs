using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService
{
    public interface IReporteService
    {
        /// <exception cref="Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions.AutorreporteException">El usuario intenta reportar su propio comentario.</exception>
        /// <exception cref="ComentarioYaReportadoException">Se lanza si el usuario ya ha reportado este comentario previamente.</exception>
        /// <exception cref="System.Data.Entity.Infrastructure.DbUpdateException">Los datos del reporte incumplen una restricción de la base de datos.</exception>
        /// <exception cref="Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException">El comentario indicado no existe.</exception>
        /// <exception cref="System.Data.Entity.Validation.DbEntityValidationException">El motivo es nulo o supera los 1000 caracteres.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        long ReportarComentario(long autorId, long comentarioId, string motivo, int umbralRevision);
    }
}