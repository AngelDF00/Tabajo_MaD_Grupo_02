using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.Entities;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.EtiquetaService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class Editar : System.Web.UI.Page
    {
        [Inject]
        public IComentarioService comentarioService { get; set; }

        [Inject]
        public IEtiquetaService etiquetaService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            try
            {
                if (!ObtenerComentarioId(out long comentarioId))
                {
                    MostrarErrorCarga("EditarComentarioNoExiste");
                    return;
                }

                ComentarioDto comentario = comentarioService.find(comentarioId);
                txtComent.Text = comentario.Texto;
                CargarEtiquetasComentario(comentarioId);
            }
            catch (Exception ex) when (ex is InstanceNotFoundException || ex is KeyNotFoundException)
            {
                MostrarErrorCarga("EditarComentarioNoExiste");
            }
            catch (EntityException)
            {
                MostrarErrorCarga("EditarComentarioError");
            }
        }

        private void CargarEtiquetasComentario(long comentarioId)
        {
            if (etiquetaService == null)
            {
                return;
            }

            List<Etiqueta> etiquetasActuales = etiquetaService.ObtenerEtiquetasPorComentario(comentarioId) ?? new List<Etiqueta>();
            HashSet<string> actualesSet = new HashSet<string>(
                etiquetasActuales.Select(et => et.Nombre.Trim().ToLowerInvariant()),
                StringComparer.OrdinalIgnoreCase);

            SortedSet<string> todasLasEtiquetas = new SortedSet<string>(actualesSet, StringComparer.OrdinalIgnoreCase);
            IDictionary<string, int> nube = etiquetaService.ObtenerNubeEtiquetas();
            if (nube != null)
            {
                foreach (string nombre in nube.Keys)
                {
                    if (!string.IsNullOrWhiteSpace(nombre))
                    {
                        todasLasEtiquetas.Add(nombre.Trim().ToLowerInvariant());
                    }
                }
            }

            if (todasLasEtiquetas.Count > 0)
            {
                cblEtiquetas.Items.Clear();
                foreach (string nombre in todasLasEtiquetas)
                {
                    ListItem item = new ListItem(nombre, nombre)
                    {
                        Selected = actualesSet.Contains(nombre)
                    };
                    cblEtiquetas.Items.Add(item);
                }
                pnlEtiquetasExistentes.Visible = true;
            }
        }

        protected void BtnConfirmar_click(object sender, EventArgs e)
        {
            litError.Text = string.Empty;
            litConfirmado.Text = string.Empty;

            if (!long.TryParse(User.Identity.Name, out long usuarioId) || usuarioId <= 0)
            {
                MostrarErrorCarga("EditarComentarioSinPermiso");
                return;
            }

            if (!ObtenerComentarioId(out long comentarioId))
            {
                MostrarErrorCarga("EditarComentarioNoExiste");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtComent.Text))
            {
                litError.Text = Texto("ComentarioTextoObligatorio");
                return;
            }

            List<string> etiquetasSeleccionadas = new List<string>();
            foreach (ListItem item in cblEtiquetas.Items)
            {
                if (item.Selected && !string.IsNullOrWhiteSpace(item.Value))
                {
                    etiquetasSeleccionadas.Add(item.Value);
                }
            }

            if (!string.IsNullOrWhiteSpace(txtEtiquetasNuevas.Text))
            {
                MatchCollection palabras = Regex.Matches(txtEtiquetasNuevas.Text, @"[\p{L}\p{N}]+");
                foreach (Match palabra in palabras)
                {
                    etiquetasSeleccionadas.Add(palabra.Value);
                }
            }

            try
            {
                comentarioService.UpdateComentario(usuarioId, txtComent.Text, comentarioId, etiquetasSeleccionadas);
                txtEtiquetasNuevas.Text = string.Empty;
                CargarEtiquetasComentario(comentarioId);
                litConfirmado.Text = Texto("EditarComentarioExito");
            }
            catch (Exception ex) when (ex is InstanceNotFoundException || ex is KeyNotFoundException)
            {
                MostrarErrorCarga("EditarComentarioNoExiste");
            }
            catch (UnauthorizedAccessException)
            {
                MostrarErrorCarga("EditarComentarioSinPermiso");
            }
            catch (ComentarioEnRevisionException)
            {
                MostrarErrorCarga("EditarComentarioEnRevision");
            }
            catch (Exception)
            {
                litError.Text = Texto("EditarComentarioError");
            }
        }

        private bool ObtenerComentarioId(out long comentarioId)
        {
            return long.TryParse(Request.QueryString["comentarioId"], out comentarioId) && comentarioId > 0;
        }

        private void MostrarErrorCarga(string clave)
        {
            lblComent.Visible = false;
            txtComent.Visible = false;
            pnlEtiquetasExistentes.Visible = false;
            lblEtiquetasNuevas.Visible = false;
            txtEtiquetasNuevas.Visible = false;
            btnConfirmar.Visible = false;
            litError.Text = Texto(clave);
        }

        private string Texto(string clave)
        {
            return (string)GetGlobalResourceObject("TextosWeb", clave);
        }
    }
}
