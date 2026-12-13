using System;
using System.Configuration;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using Es.Udc.DotNet.ModelUtil.Exceptions;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ReporteService;
using Ninject;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class Reportar : System.Web.UI.Page
    {
        private const int UmbralRevisionPorDefecto = 3;
        private const int TamanoBusquedaComentarios = 100;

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
                    ObtenerTexto("ReportarComentarioInvalido", "El comentario especificado no es válido."));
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
                    ObtenerTexto("ReportarComentarioInvalido", "El comentario especificado no es válido."));
                return;
            }

            string motivo = (txtMotivo.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(motivo) || motivo.Length > 1000)
            {
                MostrarError(ObtenerTexto("ReportarMotivoLongitud", "Debes indicar un motivo de hasta 1000 caracteres."));
                return;
            }

            try
            {
                long autorId = ObtenerUsuarioActualId();

                if (ReporteService == null)
                {
                    MostrarError(ObtenerTexto("ReportarErrorServicio", "El servicio de reportes no está disponible."));
                    return;
                }

                ReporteService.ReportarComentario(autorId, ComentarioId, motivo, UmbralRevision);

                pnlFormularioReporte.Visible = false;
                lblError.Visible = false;
                lblExito.Text = Server.HtmlEncode(
                    ObtenerTexto("ReportarExito", "El reporte se ha registrado correctamente."));
                lblExito.Visible = true;
                lnkVolverFueraPanel.NavigateUrl = ResolverUrlRetorno();
                lnkVolverFueraPanel.Visible = true;
            }
            catch (UnauthorizedAccessException)
            {
                MostrarError(ObtenerTexto("ReportarRequiereAcceso", "Debes iniciar sesión para reportar un comentario."));
            }
            catch (ComentarioYaReportadoException)
            {
                MostrarError(ObtenerTexto("ReportarDuplicado", "Ya has reportado este comentario anteriormente."));
            }
            catch (InstanceNotFoundException)
            {
                OcultarFormularioConEnlace(
                    ObtenerTexto("ReportarNoExiste", "El comentario indicado ya no existe."));
            }
            catch (InvalidOperationException ex)
            {
                MostrarError(string.IsNullOrWhiteSpace(ex.Message)
                    ? ObtenerTexto("ReportarPropioComentario", "No puedes reportar tu propio comentario.")
                    : ex.Message);
            }
            catch (DbEntityValidationException)
            {
                MostrarError(ObtenerTexto("ReportarMotivoLongitud", "El motivo es obligatorio y no puede superar los 1000 caracteres."));
            }
            catch (DbUpdateException)
            {
                MostrarError(ObtenerTexto("ReportarDuplicado", "No se ha podido registrar el reporte (posible reporte duplicado)."));
            }
            catch (EntityException)
            {
                MostrarError(ObtenerTexto("ReportarErrorBaseDatos", "No se ha podido acceder a la base de datos en este momento."));
            }
            catch (Exception)
            {
                MostrarError(ObtenerTexto("ReportarErrorGeneral", "Ha ocurrido un error al registrar el reporte."));
            }
        }

        private void CargarInfoComentarioSiDisponible()
        {
            if (ComentarioService == null || ProductoId <= 0)
            {
                return;
            }

            try
            {
                Block<ComentarioDto> bloque = ComentarioService.FindComentariosByProducto(
                    ProductoId, 1, TamanoBusquedaComentarios);

                ComentarioDto comentario = bloque?.items?.FirstOrDefault(c => c.ComentarioId == ComentarioId);
                if (comentario == null)
                {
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
                        ObtenerTexto("ReportarPropioComentario", "No puedes reportar tu propio comentario."));
                    return;
                }

                if (comentario.enRevision)
                {
                    OcultarFormularioConEnlace(
                        ObtenerTexto("ReportarYaEnRevision", "Este comentario ya se encuentra en revisión."));
                }
            }
            catch (Exception)
            {
                // Si no se puede precargar el texto, se permite continuar con el formulario por ID.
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

        private string ObtenerTexto(string clave, string valorPorDefecto)
        {
            object recurso = GetGlobalResourceObject("TextosWeb", clave);
            string texto = recurso as string;
            return !string.IsNullOrWhiteSpace(texto) ? texto : valorPorDefecto;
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