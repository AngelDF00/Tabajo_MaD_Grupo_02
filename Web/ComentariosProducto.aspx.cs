using System;

namespace Es.Udc.DotNet.PracticaMAD.Web
{
    public partial class ComentariosProducto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string url = ResolveUrl("~/Pages/Comentarios/ComentariosProducto.aspx") + Request.Url.Query;
            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
