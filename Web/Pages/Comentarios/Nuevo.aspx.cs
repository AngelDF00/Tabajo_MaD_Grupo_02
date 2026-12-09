using Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ComentarioService;
using Ninject;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Security;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios
{
    public partial class Nuevo : System.Web.UI.Page
    {
        [Inject]
        public IComentarioService comentarioService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated)
            {
                FormsAuthentication.RedirectToLoginPage();
            }
        }

        protected void btnCreate_click(object sender, EventArgs e)
        {
            long idUsuario = long.Parse(User.Identity.Name);
            long productoId = long.Parse(Request.QueryString["productoId"]);
            List<string> etiquetas = new List<string>();

            string etiquetasString = txtEtiquetas.Text;

            if (!string.IsNullOrWhiteSpace(etiquetasString))
            {
                MatchCollection palabras = Regex.Matches(
                    etiquetasString,
                    @"[\p{L}\p{N}]+");

                foreach (Match palabra in palabras)
                {
                    etiquetas.Add(palabra.Value);
                }
            }

            comentarioService.CreateComentario(idUsuario, productoId, txtComent.Text, etiquetas);

            litCreado.Text = (string)GetGlobalResourceObject("TextosWeb", "ComentarioCreado");
        }
    }
}
