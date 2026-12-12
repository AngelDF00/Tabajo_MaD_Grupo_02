using System;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.SessionState;
using Google.Apis.Auth;
using Newtonsoft.Json.Linq;

namespace Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios
{
    internal static class IdentidadGoogle
    {
        internal static string ClientId => WebConfigurationManager.AppSettings["GoogleClientId"];

        internal static string ObtenerNonce(HttpSessionState sesion, string clave)
        {
            string nonce = (string)sesion[clave];
            if (nonce == null)
            {
                nonce = Guid.NewGuid().ToString("N");
                sesion[clave] = nonce;
            }

            return nonce;
        }

        internal static async Task<GoogleJsonWebSignature.Payload> VerificarAsync(
            HttpSessionState sesion, string claveNonce, string token)
        {
            string nonceEsperado = (string)sesion[claveNonce];
            sesion.Remove(claveNonce);

            string clientId = ClientId;
            if (string.IsNullOrWhiteSpace(clientId) ||
                string.IsNullOrEmpty(nonceEsperado) || token.Length > 10000)
                return null;

            var identidad = await GoogleJsonWebSignature.ValidateAsync(
                token, new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { clientId }
                });

            string payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight((payload.Length + 3) / 4 * 4, '=');
            string json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
            string nonceRecibido = (string)JObject.Parse(json)["nonce"];

            if (!string.Equals(nonceRecibido, nonceEsperado, StringComparison.Ordinal) ||
                !identidad.EmailVerified || string.IsNullOrWhiteSpace(identidad.Email) ||
                string.IsNullOrWhiteSpace(identidad.Subject))
                return null;

            return identidad;
        }
    }
}
