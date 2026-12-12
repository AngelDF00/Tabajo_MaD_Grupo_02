using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.NubeEtiquetas
{
    public partial class NubeEtiquetas : System.Web.UI.UserControl
    {
        private const double TamanoMinEm = 0.85;
        private const double TamanoMaxEm = 2.10;

        [Inject]
        public IEtiquetaService EtiquetaService { get; set; }

        private int minCount = 1;
        private int maxCount = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            //CargarNube();
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            if (!IsPostBack)
            {
                CargarNube();
            }
        }

        public void CargarNube()
        {
            if (EtiquetaService == null)
            {
                lblSinEtiquetas.Visible = true;
                rptEtiquetas.Visible = false;
                return;
            }

            IDictionary<string, int> nube = EtiquetaService.ObtenerNubeEtiquetas();

            if (nube == null || nube.Count == 0)
            {
                lblSinEtiquetas.Visible = true;
                rptEtiquetas.Visible = false;
                return;
            }

            var itemsOrdenados = nube
                .Where(kvp => !string.IsNullOrWhiteSpace(kvp.Key) && kvp.Value > 0)
                .OrderBy(kvp => kvp.Key)
                .ToList();

            if (itemsOrdenados.Count == 0)
            {
                lblSinEtiquetas.Visible = true;
                rptEtiquetas.Visible = false;
                return;
            }

            minCount = itemsOrdenados.Min(x => x.Value);
            maxCount = itemsOrdenados.Max(x => x.Value);

            lblSinEtiquetas.Visible = false;
            rptEtiquetas.Visible = true;
            rptEtiquetas.DataSource = itemsOrdenados;
            rptEtiquetas.DataBind();
        }

        protected void rptEtiquetas_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            {
                return;
            }

            var item = (KeyValuePair<string, int>)e.Item.DataItem;
            var lnkEtiqueta = (HyperLink)e.Item.FindControl("lnkEtiqueta");

            if (lnkEtiqueta == null)
            {
                return;
            }

            string nombreEtiqueta = item.Key.Trim().ToLowerInvariant();
            int cantidad = item.Value;

            lnkEtiqueta.Text = string.Format("{0} ({1})", Server.HtmlEncode(nombreEtiqueta), cantidad);
            string clave = cantidad == 1 ? "NubeEtiquetaUnComentario" : "NubeEtiquetaVariosComentarios";
            lnkEtiqueta.ToolTip = string.Format((string)GetGlobalResourceObject("TextosWeb", clave), cantidad, nombreEtiqueta);
            lnkEtiqueta.NavigateUrl = "~/Pages/Comentarios/PorEtiqueta.aspx?etiqueta=" + Server.UrlEncode(nombreEtiqueta);

            double tamanoEm = CalcularTamanoFuenteEm(cantidad, minCount, maxCount);
            lnkEtiqueta.Style["font-size"] = string.Format(CultureInfo.InvariantCulture, "{0:0.00}em", tamanoEm);
        }

        private static double CalcularTamanoFuenteEm(int count, int min, int max)
        {
            if (max <= min)
            {
                return (TamanoMinEm + TamanoMaxEm) / 2.0;
            }

            double proporcion = (double)(count - min) / (max - min);
            return TamanoMinEm + proporcion * (TamanoMaxEm - TamanoMinEm);
        }
    }
}