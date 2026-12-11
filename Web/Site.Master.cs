using System;
using System.Web.UI.WebControls;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web
{
    public partial class Site : System.Web.UI.MasterPage
    {
        [Inject]
        public IEtiquetaService EtiquetaService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (ucNubeEtiquetas != null && EtiquetaService != null && ucNubeEtiquetas.EtiquetaService == null)
            {
                ucNubeEtiquetas.EtiquetaService = EtiquetaService;
                ucNubeEtiquetas.CargarNube();
            }
        }

        protected void OcultarEnlacePaginaActual(object sender, EventArgs e)
        {
            HyperLink enlace = (HyperLink)sender;
            enlace.Visible = !string.Equals(
                Request.AppRelativeCurrentExecutionFilePath,
                enlace.NavigateUrl,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}