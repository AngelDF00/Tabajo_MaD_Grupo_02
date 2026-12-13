using System;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web
{
    public partial class Site : System.Web.UI.MasterPage
    {
        [Inject]
        public IEtiquetaService EtiquetaService { get; set; }

        protected string IdiomaActual => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

        protected string UrlIdioma(string idioma)
        {
            var parametros = HttpUtility.ParseQueryString(Request.Url.Query);
            parametros["idioma"] = idioma;
            return Request.Url.AbsolutePath + "?" + parametros;
        }

        internal static string ConservarDestino(string pagina, string destino)
        {
            return string.IsNullOrEmpty(destino)
                ? pagina
                : pagina + "?ReturnUrl=" + HttpUtility.UrlEncode(destino);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (ucNubeEtiquetas != null && EtiquetaService != null && ucNubeEtiquetas.EtiquetaService == null)
            {
                ucNubeEtiquetas.EtiquetaService = EtiquetaService;
                if (System.Web.UI.ScriptManager.GetCurrent(Page)?.IsInAsyncPostBack != true)
                {
                    ucNubeEtiquetas.CargarNube();
                }
            }
        }

        protected void OcultarEnlacePaginaActual(object sender, EventArgs e)
        {
            HyperLink enlace = (HyperLink)sender;
            string rutaActual = Request.AppRelativeCurrentExecutionFilePath;
            enlace.Visible = !string.Equals(rutaActual, enlace.NavigateUrl, StringComparison.OrdinalIgnoreCase);

            if (enlace.ID == "lnkMenuAcceso" &&
                string.Equals(rutaActual, "~/Pages/Usuarios/Registro.aspx", StringComparison.OrdinalIgnoreCase))
            {
                enlace.NavigateUrl = ConservarDestino(enlace.NavigateUrl, Request.QueryString["ReturnUrl"]);
            }
        }
    }
}
