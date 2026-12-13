using System;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions
{
    public sealed class AutovaloracionException : InvalidOperationException
    {
        public AutovaloracionException() : base("Un vendedor no puede valorarse a sí mismo.")
        {
        }
    }
}
