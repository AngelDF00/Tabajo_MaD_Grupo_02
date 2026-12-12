using System;
using Es.Udc.DotNet.ModelUtil.Exceptions;

namespace Es.Udc.DotNet.PracticaMAD.Model.UsuarioService
{
    public interface IUsuarioService
    {
        /// <exception cref="ArgumentNullException">No se han proporcionado los datos del perfil.</exception>
        /// <exception cref="ArgumentException">Datos de registro inválidos.</exception>
        /// <exception cref="DuplicateInstanceException">El login ya existe.</exception>
        /// <exception cref="System.Data.Entity.Infrastructure.DbUpdateException">La base de datos rechaza los cambios del usuario.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        long RegistrarUsuario(string login, string contrasena, DatosPerfilUsuario datos);

        /// <exception cref="ArgumentNullException">No se han proporcionado los datos del perfil.</exception>
        /// <exception cref="ArgumentException">El identificador de Google, el login o los datos del perfil son inválidos.</exception>
        /// <exception cref="DuplicateInstanceException">El login, el correo o el identificador de Google ya están en uso.</exception>
        /// <exception cref="System.Data.Entity.Infrastructure.DbUpdateException">La base de datos rechaza los cambios del usuario.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        long RegistrarUsuarioGoogle(string googleSubject, string login, DatosPerfilUsuario datos);

        /// <exception cref="ArgumentException">El identificador de Google es inválido.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        long? EncontrarUsuarioPorGoogle(string googleSubject);

        /// <exception cref="ArgumentException">Datos de acceso inválidos.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        long? Autenticar(string login, string contrasena);

        /// <exception cref="InstanceNotFoundException">El usuario no existe.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        PerfilUsuario ObtenerPerfil(long usuarioId);

        /// <exception cref="InstanceNotFoundException">El usuario no existe.</exception>
        /// <exception cref="ArgumentNullException">No se han proporcionado los datos del perfil.</exception>
        /// <exception cref="ArgumentException">Datos del perfil inválidos.</exception>
        /// <exception cref="System.Data.Entity.Infrastructure.DbUpdateException">La base de datos rechaza los cambios del usuario.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        void ActualizarPerfil(long usuarioId, DatosPerfilUsuario datos);

        /// <exception cref="InstanceNotFoundException">El usuario no existe.</exception>
        /// <exception cref="ArgumentException">Contraseña nueva inválida.</exception>
        /// <exception cref="ContrasenaActualIncorrectaException">La contraseña actual no coincide.</exception>
        /// <exception cref="System.Data.Entity.Infrastructure.DbUpdateException">La base de datos rechaza los cambios del usuario.</exception>
        /// <exception cref="System.Data.Entity.Core.EntityException">Entity Framework no puede acceder a la base de datos o ejecutar una consulta.</exception>
        void CambiarContrasena(long usuarioId, string contrasenaActual,
            string contrasenaNueva);
    }
}