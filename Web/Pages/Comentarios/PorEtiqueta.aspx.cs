using System;
using System.Web.UI;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class PorEtiqueta : Page
    {
        private const int TamanoPagina = 10;

        [Inject]
        public IEtiquetaService EtiquetaService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            string etiqueta = (Request.QueryString["etiqueta"] ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(etiqueta))
            {
                litEtiqueta.Text = (string)GetGlobalResourceObject("TextosWeb", "EtiquetaNinguna");
                MostrarMensaje((string)GetGlobalResourceObject("TextosWeb", "EtiquetaNoIndicada"));
                return;
            }

            litEtiqueta.Text = Server.HtmlEncode(etiqueta);

            if (EtiquetaService == null)
            {
                MostrarMensaje((string)GetGlobalResourceObject("TextosWeb", "EtiquetaErrorServicio"));
                return;
            }

            int pagina = 1;
            int.TryParse(Request.QueryString["pagina"], out pagina);
            if (pagina < 1)
            {
                pagina = 1;
            }

            Block<Comentario> resultado = EtiquetaService.ObtenerComentariosPorEtiqueta(
                etiqueta, pagina, TamanoPagina);

            if (resultado == null || resultado.items == null || resultado.items.Count == 0)
            {
                MostrarMensaje((string)GetGlobalResourceObject("TextosWeb", "EtiquetaSinComentarios"));
                return;
            }

            rptComentarios.DataSource = resultado.items;
            rptComentarios.DataBind();

            ConfigurarPaginacion(etiqueta, pagina, resultado.existMoreItems);
        }

        private void MostrarMensaje(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.Visible = true;
            rptComentarios.Visible = false;
            lnkAnterior.Visible = false;
            lnkSiguiente.Visible = false;
        }

        private void ConfigurarPaginacion(string etiqueta, int paginaActual, bool hayMas)
        {
            string etiquetaCodificada = Server.UrlEncode(etiqueta);

            if (paginaActual > 1)
            {
                lnkAnterior.Visible = true;
                lnkAnterior.NavigateUrl = string.Format(
                    "~/Pages/Comentarios/PorEtiqueta.aspx?etiqueta={0}&pagina={1}",
                    etiquetaCodificada, paginaActual - 1);
            }

            if (hayMas)
            {
                lnkSiguiente.Visible = true;
                lnkSiguiente.NavigateUrl = string.Format(
                    "~/Pages/Comentarios/PorEtiqueta.aspx?etiqueta={0}&pagina={1}",
                    etiquetaCodificada, paginaActual + 1);
            }
        }
    }
}