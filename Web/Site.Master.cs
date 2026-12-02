using System;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.PracticaMAD.Web
{
    public partial class Site : System.Web.UI.MasterPage
    {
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
