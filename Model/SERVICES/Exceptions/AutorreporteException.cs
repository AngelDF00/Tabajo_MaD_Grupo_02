using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions
{
    public sealed class AutorreporteException : InvalidOperationException
    {
        public AutorreporteException() : base("Un usuario no puede reportar su propio comentario.")
        {
        }
    }
}
