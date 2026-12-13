using System;
using System.Collections.Generic;
using System.Linq;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService
{
    public sealed class CacheBusquedasProductos
    {
        private const int Capacidad = 5;
        private readonly object sincronizacion = new object();
        private readonly List<KeyValuePair<string, List<ProductoDto>>> busquedas =
            new List<KeyValuePair<string, List<ProductoDto>>>(Capacidad);

        internal Block<ProductoDto> ObtenerPagina(
            string palabraClave, int pagina, int cantidad, Func<List<ProductoDto>> cargar)
        {
            lock (sincronizacion)
            {
                int indice = busquedas.FindIndex(busqueda =>
                    StringComparer.Ordinal.Equals(busqueda.Key, palabraClave));
                List<ProductoDto> productos;
                if (indice >= 0)
                {
                    productos = busquedas[indice].Value;
                    busquedas.RemoveAt(indice);
                }
                else
                {
                    productos = cargar();
                    if (busquedas.Count == Capacidad)
                    {
                        busquedas.RemoveAt(Capacidad - 1);
                    }
                }

                busquedas.Insert(0, new KeyValuePair<string, List<ProductoDto>>(palabraClave, productos));
                long inicio = (long)(pagina - 1) * cantidad;
                if (inicio >= productos.Count)
                {
                    return new Block<ProductoDto>(false, new List<ProductoDto>());
                }

                List<ProductoDto> elementos = productos.Skip((int)inicio).Take(cantidad)
                    .Select(producto => producto.Copiar()).ToList();
                return new Block<ProductoDto>(inicio + elementos.Count < productos.Count, elementos);
            }
        }

        internal void InvalidarProducto(long productoId)
        {
            lock (sincronizacion)
            {
                busquedas.RemoveAll(busqueda =>
                    busqueda.Value.Any(producto => producto.ProductoId == productoId));
            }
        }
    }
}
