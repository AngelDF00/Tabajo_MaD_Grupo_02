using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Ninject;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Security;
using System.Web.UI.WebControls;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class Nuevo : System.Web.UI.Page
    {
        [Inject]
        public IComentarioService comentarioService { get; set; }

        [Inject]
        public IEtiquetaService etiquetaService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated)
            {
                FormsAuthentication.RedirectToLoginPage();
                return;
            }

            if (!IsPostBack)
            {
                if (long.TryParse(Request.QueryString["productoId"], out long productoId) && productoId > 0)
                {
                    lnkVolverComentarios.NavigateUrl = UrlComentarios(productoId);
                    lnkVolverComentarios.Visible = true;
                }

                CargarEtiquetasExistentes();
            }
        }

        private void CargarEtiquetasExistentes()
        {
            if (etiquetaService == null)
            {
                return;
            }

            IDictionary<string, int> nube = etiquetaService.ObtenerNubeEtiquetas();
            if (nube != null && nube.Count > 0)
            {
                cblEtiquetasExistentes.DataSource = nube.Keys.OrderBy(k => k).ToList();
                cblEtiquetasExistentes.DataBind();
                pnlEtiquetasExistentes.Visible = true;
            }
        }

        protected void btnCreate_click(object sender, EventArgs e)
        {
            if (!long.TryParse(User.Identity.Name, out long idUsuario) || idUsuario <= 0)
            {
                FormsAuthentication.RedirectToLoginPage();
                return;
            }

            if (!long.TryParse(Request.QueryString["productoId"], out long productoId) || productoId <= 0)
            {
                litError.Text = (string)GetGlobalResourceObject("TextosWeb", "ProductoInvalido");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtComent.Text))
            {
                litError.Text = (string)GetGlobalResourceObject("TextosWeb", "ComentarioTextoObligatorio");
                return;
            }

            List<string> etiquetas = new List<string>();

            foreach (ListItem item in cblEtiquetasExistentes.Items)
            {
                if (item.Selected && !string.IsNullOrWhiteSpace(item.Value))
                {
                    etiquetas.Add(item.Value);
                }
            }

            string etiquetasString = txtEtiquetas.Text;
            if (!string.IsNullOrWhiteSpace(etiquetasString))
            {
                MatchCollection palabras = Regex.Matches(etiquetasString, @"[\p{L}\p{N}]+");
                foreach (Match palabra in palabras)
                {
                    etiquetas.Add(palabra.Value);
                }
            }

            comentarioService.CreateComentario(idUsuario, productoId, txtComent.Text, etiquetas);

            Session[ComentariosProducto.ClaveComentarioCreado] = productoId;
            Response.Redirect(ResolveUrl(UrlComentarios(productoId)), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private static string UrlComentarios(long productoId)
        {
            return "~/Pages/Comentarios/ComentariosProducto.aspx?productoId=" +
                productoId.ToString(CultureInfo.InvariantCulture);
        }
    }
}