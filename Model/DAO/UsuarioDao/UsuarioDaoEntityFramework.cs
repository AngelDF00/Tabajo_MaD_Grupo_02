using System.Linq;
using Es.Udc.DotNet.ModelUtil.Dao;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;

namespace Es.Udc.DotNet.PracticaMAD.Model.UsuarioDao
{
    public class UsuarioDaoEntityFramework :
        GenericDaoEntityFramework<Usuario, long>, IUsuarioDao
    {
        public Usuario FindByLogin(string login)
        {
            return Context.Set<Usuario>()
                .SingleOrDefault(usuario => usuario.Login == login);
        }
        public Usuario FindByGoogleSubject(string googleSubject)
        {
            return Context.Set<Usuario>()
                .SingleOrDefault(usuario => usuario.GoogleSubject == googleSubject);
        }

        public bool ExisteCorreo(string correo)
        {
            string correoNormalizado = correo.ToUpperInvariant();
            return Context.Set<Usuario>()
                .Any(usuario => usuario.Correo.ToUpper() == correoNormalizado);
        }
    }
}