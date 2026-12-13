using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions
{
    public sealed class ComentarioProductoPropioException : InvalidOperationException
    {
        public ComentarioProductoPropioException() : base("El autor es el vendedor del producto.")
        {
        }
    }
}
