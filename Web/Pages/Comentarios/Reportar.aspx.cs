using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService;
using Ninject;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class Reportar : System.Web.UI.Page
    {
        private const int UmbralRevisionPorDefecto = 3;

        [Inject]
        public IReporteService ReporteService { get; set; }

        [Inject]
        public IComentarioService ComentarioService { get; set; }

        protected long ComentarioId
        {
            get
            {
                long id;
                return long.TryParse(Request.QueryString["comentarioId"], out id) && id > 0 ? id : 0;
            }
        }

        protected long ProductoId
        {
            get
            {
                long id;
                return long.TryParse(Request.QueryString["productoId"], out id) && id > 0 ? id : 0;
            }
        }

        private int UmbralRevision
        {
            get
            {
                string raw = ConfigurationManager.AppSettings["ReporteUmbralRevision"];
                if (int.TryParse(raw, out int umbral) && umbral >= 1)
                {
                    return umbral;
                }

                return UmbralRevisionPorDefecto;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            string urlRetorno = ResolverUrlRetorno();
            lnkVolver.NavigateUrl = urlRetorno;
            lnkVolverFueraPanel.NavigateUrl = urlRetorno;

            if (ComentarioId <= 0)
            {
                OcultarFormularioConEnlace(
                    ObtenerTexto("ReportarComentarioInvalido"));
                return;
            }

            lblComentarioId.Text = ComentarioId.ToString();
            CargarInfoComentarioSiDisponible();
        }

        protected void btnEnviarReporte_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            if (ComentarioId <= 0)
            {
                OcultarFormularioConEnlace(
                    ObtenerTexto("ReportarComentarioInvalido"));
                return;
            }

            string motivo = (txtMotivo.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(motivo) || motivo.Length > 1000)
            {
                MostrarError(ObtenerTexto("ReportarMotivoLongitud"));
                return;
            }

            try
            {
                long autorId = ObtenerUsuarioActualId();

                if (ReporteService == null)
                {
                    MostrarError(ObtenerTexto("ReportarErrorServicio"));
                    return;
                }

                ReporteService.ReportarComentario(autorId, ComentarioId, motivo, UmbralRevision);

                pnlFormularioReporte.Visible = false;
                lblError.Visible = false;
                lblExito.Text = Server.HtmlEncode(
                    ObtenerTexto("ReportarExito"));
                lblExito.Visible = true;
                lnkVolverFueraPanel.NavigateUrl = ResolverUrlRetorno();
                lnkVolverFueraPanel.Visible = true;
            }
            catch (UnauthorizedAccessException)
            {
                MostrarError(ObtenerTexto("ReportarRequiereAcceso"));
            }
            catch (ComentarioYaReportadoException)
            {
                MostrarError(ObtenerTexto("ReportarDuplicado"));
            }
            catch (ComentarioEnRevisionException)
            {
                OcultarFormularioConEnlace(
                    ObtenerTexto("ReportarYaEnRevision"));
            }
            catch (InstanceNotFoundException)
            {
                OcultarFormularioConEnlace(
                    ObtenerTexto("ReportarNoExiste"));
            }
            catch (KeyNotFoundException)
            {
                OcultarFormularioConEnlace(
                    ObtenerTexto("ReportarNoExiste"));
            }
            catch (AutorreporteException)
            {
                MostrarError(ObtenerTexto("ReportarPropioComentario"));
            }
            catch (DbEntityValidationException)
            {
                MostrarError(ObtenerTexto("ReportarMotivoLongitud"));
            }
            catch (DbUpdateException)
            {
                MostrarError(ObtenerTexto("ReportarDuplicado"));
            }
            catch (EntityException)
            {
                MostrarError(ObtenerTexto("ReportarErrorBaseDatos"));
            }
            catch (Exception)
            {
                MostrarError(ObtenerTexto("ReportarErrorGeneral"));
            }
        }

        private void CargarInfoComentarioSiDisponible()
        {
            if (ComentarioService == null)
            {
                return;
            }

            try
            {
                ComentarioDto comentario = ComentarioService.find(ComentarioId);
                if (comentario == null)
                {
                    OcultarFormularioConEnlace(ObtenerTexto("ReportarNoExiste"));
                    return;
                }

                if (ProductoId > 0 && !PerteneceAlProducto(ComentarioId, ProductoId))
                {
                    OcultarFormularioConEnlace(ObtenerTexto("ReportarComentarioInvalido"));
                    return;
                }

                if (!string.IsNullOrWhiteSpace(comentario.Texto))
                {
                    lblTextoComentario.Text = Server.HtmlEncode(comentario.Texto);
                    pnlTextoComentario.Visible = true;
                }

                if (Request.IsAuthenticated &&
                    long.TryParse(User.Identity.Name, out long usuarioActualId) &&
                    comentario.AutorId == usuarioActualId)
                {
                    OcultarFormularioConEnlace(
                        ObtenerTexto("ReportarPropioComentario"));
                    return;
                }

                if (comentario.enRevision)
                {
                    OcultarFormularioConEnlace(
                        ObtenerTexto("ReportarYaEnRevision"));
                }
            }
            catch (Es.Udc.DotNet.ModelUtil.Exceptions.InstanceNotFoundException)
            {
                OcultarFormularioConEnlace(ObtenerTexto("ReportarNoExiste"));
            }
            catch (System.Collections.Generic.KeyNotFoundException)
            {
                OcultarFormularioConEnlace(ObtenerTexto("ReportarNoExiste"));
            }
            catch (Exception)
            {
                // Si falla una consulta no esperada al precargar, se permite continuar con el formulario por ID.
            }
        }

        private bool PerteneceAlProducto(long comentarioId, long productoId)
        {
            int pagina = 1;
            const int tamanoPagina = 50;

            while (true)
            {
                Block<ComentarioDto> bloque = ComentarioService.FindComentariosByProducto(productoId, pagina, tamanoPagina);
                if (bloque == null || bloque.items == null || bloque.items.Count == 0)
                {
                    return false;
                }

                if (bloque.items.Any(c => c.ComentarioId == comentarioId))
                {
                    return true;
                }

                if (!bloque.existMoreItems)
                {
                    return false;
                }

                pagina++;
            }
        }

        private long ObtenerUsuarioActualId()
        {
            if (User != null &&
                User.Identity != null &&
                User.Identity.IsAuthenticated &&
                long.TryParse(User.Identity.Name, out long usuarioId) &&
                usuarioId > 0)
            {
                return usuarioId;
            }

            throw new UnauthorizedAccessException();
        }

        private string ResolverUrlRetorno()
        {
            if (ProductoId > 0)
            {
                return string.Format("~/Pages/Productos/Detalle.aspx?productoId={0}", ProductoId);
            }

            return "~/Inicio.aspx";
        }

        private string ObtenerTexto(string clave)
        {
            return (string)GetGlobalResourceObject("TextosWeb", clave);
        }

        private void OcultarFormularioConEnlace(string mensajeError)
        {
            pnlFormularioReporte.Visible = false;
            MostrarError(mensajeError);
            lnkVolverFueraPanel.NavigateUrl = ResolverUrlRetorno();
            lnkVolverFueraPanel.Visible = true;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = Server.HtmlEncode(mensaje);
            lblError.Visible = true;
        }
    }
}