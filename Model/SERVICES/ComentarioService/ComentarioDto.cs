using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService
{
    public class ComentarioDto
    {
        public long ComentarioId { get; set; }
        public string NombreAutor { get; set; }
        public long AutorId { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Texto { get; set; }
        public bool enRevision { get; set; }
    }
}
