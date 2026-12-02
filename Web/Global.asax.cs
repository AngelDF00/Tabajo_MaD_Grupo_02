using System;
using System.Data.Entity;
using System.Web;
using System.Web.UI;
using Es.Udc.DotNet.PracticaMAD.Model.DAO;
using Es.Udc.DotNet.PracticaMAD.Model.DAO.EtiquetaDao;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ProductoService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioDao;
using Es.Udc.DotNet.PracticaMAD.Model.UsuarioService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web
{
    public class Global : HttpApplication
    {
        private static readonly object ClaveContexto = new object();
        private static IKernel kernel;

        protected void Application_Start(object sender, EventArgs e)
        {
            kernel = new StandardKernel();
            kernel.Bind<DbContext>().ToMethod(_ => ObtenerContextoDePeticion());

            kernel.Bind<IUsuarioDao>().To<UsuarioDaoEntityFramework>();
            kernel.Bind<IUsuarioService>().To<UsuarioService>();
            kernel.Bind<IProductoDao>().To<ProductoDaoEntityFramework>();
            kernel.Bind<IProductoService>().To<ProductoService>();
            kernel.Bind<IComentarioDao>().To<ComentarioDaoEntityFramework>();
            kernel.Bind<IComentarioService>().To<ComentarioService>();
            kernel.Bind<IValoracionDao>().To<ValoracionDaoEntityFramework>();
            kernel.Bind<IValoracionService>().To<ValoracionService>();
            kernel.Bind<IReporteDao>().To<ReporteDaoEntityFramework>();
            kernel.Bind<IReporteService>().To<ReporteService>();
            kernel.Bind<IEtiquetaDao>().To<EtiquetaDaoEntityFramework>();
            kernel.Bind<IEtiquetaService>().To<EtiquetaService>();
        }

        protected void Application_PreRequestHandlerExecute(object sender, EventArgs e)
        {
            if (Context.CurrentHandler is Page pagina)
            {
                kernel.Inject(pagina);
            }
        }

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            if (Context.Items[ClaveContexto] is DbContext contexto)
            {
                Context.Items.Remove(ClaveContexto);
                contexto.Dispose();
            }
        }

        protected void Application_End(object sender, EventArgs e)
        {
            kernel?.Dispose();
        }

        private static DbContext ObtenerContextoDePeticion()
        {
            HttpContext peticion = HttpContext.Current;
            DbContext contexto = peticion.Items[ClaveContexto] as DbContext;

            if (contexto == null)
            {
                contexto = new MarketplaceEntities();
                peticion.Items[ClaveContexto] = contexto;
            }

            return contexto;
        }
    }
}
