namespace Es.Udc.DotNet.PracticaMAD.Model.UsuarioService
{
    public class PerfilUsuario
    {
        public long UsuarioId { get; set; }
        public string Login { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Idioma { get; set; }
        public string Pais { get; set; }
        public bool TieneContrasenaLocal { get; set; }
    }
}