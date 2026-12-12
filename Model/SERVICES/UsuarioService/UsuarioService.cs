using System;
using System.Data.Entity;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioDao;

namespace Es.Udc.DotNet.PracticaMAD.Model.UsuarioService
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioDao usuarioDao;
        private readonly DbContext contexto;

        public UsuarioService(IUsuarioDao usuarioDao, DbContext contexto)
        {
            this.usuarioDao = usuarioDao;
            this.contexto = contexto;
        }

        public long RegistrarUsuario(string login, string contrasena, DatosPerfilUsuario datos)
        {
            return Registrar(login, contrasena, null, datos);
        }

        public long RegistrarUsuarioGoogle(string googleSubject, string login, DatosPerfilUsuario datos)
        {
            ValidarGoogleSubject(googleSubject);
            return Registrar(login, null, googleSubject, datos);
        }

        public long? EncontrarUsuarioPorGoogle(string googleSubject)
        {
            ValidarGoogleSubject(googleSubject);
            return usuarioDao.FindByGoogleSubject(googleSubject)?.UsuarioId;
        }

        private long Registrar(string login, string contrasena, string googleSubject, DatosPerfilUsuario datos)
        {
            if (datos == null)
                throw new ArgumentNullException(nameof(datos));

            ValidarRequerido(login, 30, nameof(login));

            if (googleSubject == null)
                ValidarRequerido(contrasena, 30, nameof(contrasena));

            ValidarRequerido(datos.Nombre, 50, nameof(datos.Nombre));
            ValidarRequerido(datos.Apellidos, 100, nameof(datos.Apellidos));
            ValidarRequerido(datos.Correo, 254, nameof(datos.Correo));

            if (datos.Idioma != null && datos.Idioma.Length > 10)
                throw new ArgumentException("Idioma demasiado largo.", nameof(datos));

            if (datos.Pais != null && datos.Pais.Length > 100)
                throw new ArgumentException("País demasiado largo.", nameof(datos));

            string loginNormalizado = login.Trim().ToLowerInvariant();
            string correo = datos.Correo.Trim();

            if (usuarioDao.FindByLogin(loginNormalizado) != null)
                throw new DuplicateInstanceException(loginNormalizado, "Usuario");

            if (googleSubject != null)
            {
                if (usuarioDao.FindByGoogleSubject(googleSubject) != null)
                    throw new DuplicateInstanceException(googleSubject, "Cuenta de Google");

                if (usuarioDao.ExisteCorreo(correo))
                    throw new DuplicateInstanceException(correo, "Correo");
            }

            Usuario usuario = new Usuario
            {
                Login = loginNormalizado,
                HashContrasena = googleSubject == null ? ContrasenaHash.Crear(contrasena) : null,
                GoogleSubject = googleSubject,
                Nombre = datos.Nombre.Trim(),
                Apellidos = datos.Apellidos.Trim(),
                Correo = correo,
                Idioma = datos.Idioma,
                Pais = datos.Pais
            };

            usuarioDao.Create(usuario);
            contexto.SaveChanges();

            return usuario.UsuarioId;
        }

        private static void ValidarGoogleSubject(string googleSubject)
        {
            ValidarRequerido(googleSubject, 255, nameof(googleSubject));

            foreach (char caracter in googleSubject)
            {
                if (caracter < '!' || caracter > '~')
                    throw new ArgumentException("Identificador de Google inválido.", nameof(googleSubject));
            }
        }
        private static void ValidarRequerido(
            string valor, int longitudMaxima, string nombreParametro)
        {
            if (string.IsNullOrWhiteSpace(valor) || valor.Length > longitudMaxima)
                throw new ArgumentException(
                    "El campo es obligatorio o supera la longitud permitida.",
                    nombreParametro);
        }

        public long? Autenticar(string login, string contrasena)
        {
            ValidarRequerido(login, 30, nameof(login));
            ValidarRequerido(contrasena, 30, nameof(contrasena));

            string loginNormalizado = login.Trim().ToLowerInvariant();
            Usuario usuario = usuarioDao.FindByLogin(loginNormalizado);

            if (usuario == null ||
                !ContrasenaHash.Verificar(contrasena, usuario.HashContrasena))
                return null;

            return usuario.UsuarioId;
        }

        public PerfilUsuario ObtenerPerfil(long usuarioId)
        {
            Usuario usuario = usuarioDao.Find(usuarioId);

            if (usuario == null)
                throw new InstanceNotFoundException(
                    usuarioId, typeof(Usuario).FullName);

            return new PerfilUsuario
            {
                UsuarioId = usuario.UsuarioId,
                Login = usuario.Login,
                Nombre = usuario.Nombre,
                Apellidos = usuario.Apellidos,
                Correo = usuario.Correo,
                Idioma = usuario.Idioma,
                Pais = usuario.Pais,
                TieneContrasenaLocal = !string.IsNullOrEmpty(usuario.HashContrasena)
            };
        }

        public void ActualizarPerfil(long usuarioId, DatosPerfilUsuario datos)
        {
            if (datos == null)
                throw new ArgumentNullException(nameof(datos));

            ValidarRequerido(datos.Nombre, 50, nameof(datos.Nombre));
            ValidarRequerido(datos.Apellidos, 100, nameof(datos.Apellidos));
            ValidarRequerido(datos.Correo, 254, nameof(datos.Correo));

            if (datos.Idioma != null && datos.Idioma.Length > 10)
                throw new ArgumentException("Idioma demasiado largo.", nameof(datos));

            if (datos.Pais != null && datos.Pais.Length > 100)
                throw new ArgumentException("País demasiado largo.", nameof(datos));

            Usuario usuario = usuarioDao.Find(usuarioId);

            usuario.Nombre = datos.Nombre.Trim();
            usuario.Apellidos = datos.Apellidos.Trim();
            usuario.Correo = datos.Correo.Trim();
            usuario.Idioma = datos.Idioma;
            usuario.Pais = datos.Pais;

            contexto.SaveChanges();
        }

        public void CambiarContrasena(
            long usuarioId, string contrasenaActual, string contrasenaNueva)
        {
            ValidarRequerido(
                contrasenaNueva, 30, nameof(contrasenaNueva));

            Usuario usuario = usuarioDao.Find(usuarioId);

            if (!ContrasenaHash.Verificar(
                contrasenaActual, usuario.HashContrasena))
                throw new ContrasenaActualIncorrectaException();

            usuario.HashContrasena = ContrasenaHash.Crear(contrasenaNueva);
            contexto.SaveChanges();
        }
    }
}