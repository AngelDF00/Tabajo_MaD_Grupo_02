using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService
{
    public class ProductoDto
    {
        public long ProductoId { get; set; }

        public string Nombre { get; set; }

        public string CategoriaNombre { get; set; }

        public DateTime FechaAlta { get; set; }

        public long VendedorId { get; set; }

        public string SeudonimoVendedor { get; set; }

        public bool TieneComentarios { get; set; }

        public bool TieneEtiquetas { get; set; }

        internal ProductoDto Copiar()
        {
            return (ProductoDto)MemberwiseClone();
        }
    }
}