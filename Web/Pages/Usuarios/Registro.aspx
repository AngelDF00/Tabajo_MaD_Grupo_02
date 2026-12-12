<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="Registro.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios.Registro"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="CabeceraRegistro" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function alternarContrasena(boton, idCampo) {
            const campo = document.getElementById(idCampo);
            const mostrar = campo.type === "password";
            campo.type = mostrar ? "text" : "password";
            boton.style.backgroundColor = mostrar ? "#2563eb" : "";
            const etiqueta = mostrar ? boton.dataset.textoOcultar : boton.dataset.textoMostrar;
            boton.setAttribute("aria-label", etiqueta);
            boton.title = etiqueta;
        }
    </script>
    <script src="https://accounts.google.com/gsi/client" defer></script>
    <script src="<%= ResolveUrl("~/Scripts/BotonGoogle.js") %>" defer></script>
</asp:Content>

<asp:Content ID="ContenidoRegistro" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h1><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, RegistroEncabezado %>" /></h1>
        <% if (AltaGooglePendiente) { %>
            <p style="color: green;"><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, RegistroGoogleVerificado %>" /></p>
        <% } else if (!string.IsNullOrWhiteSpace(GoogleClientId)) { %>
            <div id="botonRegistroGoogle" data-google-button="signup_with" data-submit="btnRegistarse"
                 data-client-id="<%= Server.HtmlEncode(GoogleClientId) %>"
                data-nonce="<%= Server.HtmlEncode(ObtenerNonceGoogle()) %>"></div>
        <% } %>
        <input type="hidden" id="googleCredential" name="googleCredential" />
        <p>
            <asp:Label ID="lblErrorReg" runat="server" ForeColor="Red"></asp:Label>
        </p>
        <p>
            <asp:Label ID="Label3" runat="server" Text="<%$ Resources:TextosWeb, Nombre %>"></asp:Label>
        </p>
        <p>
            <asp:TextBox ID="txtNombreReg" runat="server" Height="37px" Width="346px"></asp:TextBox>
        </p>
        <p>
            <asp:Label ID="Label4" runat="server" Text="<%$ Resources:TextosWeb, Apellidos %>"></asp:Label>
        </p>
        <p>
            <asp:TextBox ID="txtApellidoReg" runat="server" Height="37px" Width="346px"></asp:TextBox>
        </p>
        <p>
            <asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, CorreoElectronico %>" /></p>
        <p>
            <asp:TextBox ID="txtCorreoReg" runat="server" Height="37px" Width="346px"></asp:TextBox>
        </p>
        <p>
            <asp:Label ID="Label6" runat="server" Text="<%$ Resources:TextosWeb, NombreUsuario %>"></asp:Label>
        </p>
        <p>
            <asp:TextBox ID="txtUserReg" runat="server" Height="37px" Width="346px"></asp:TextBox>
        </p>
        <p>
            &nbsp;
        </p>
        <% if (!AltaGooglePendiente) { %>
            <p>
                <asp:Label ID="Label2" runat="server" Text="<%$ Resources:TextosWeb, Contrasena %>"></asp:Label>
            </p>
            <p>
                <asp:TextBox ID="txtContrasenaReg1" runat="server" Height="37px" TextMode="Password" Width="345px" ClientIDMode="Static"></asp:TextBox>
                <asp:Button ID="btnVerContrasenaReg" runat="server" CausesValidation="False" Height="43px" OnClientClick="alternarContrasena(this, 'txtContrasenaReg1'); return false;" Text="👁️" UseSubmitBehavior="False" Width="43px" Font-Names="Segoe UI Emoji,Apple Color Emoji,Noto Color Emoji" />
            </p>
            <p>
                <asp:Label ID="Label7" runat="server" Text="<%$ Resources:TextosWeb, ConfirmarContrasena %>"></asp:Label>
            </p>
            <p>
                <asp:TextBox ID="txtContrasenaReg2" runat="server" Height="37px" TextMode="Password" Width="345px" ClientIDMode="Static"></asp:TextBox>
                <asp:Button ID="btnVerContrasenaReg0" runat="server" CausesValidation="False" Height="43px" OnClientClick="alternarContrasena(this, 'txtContrasenaReg2'); return false;" Text="👁️" UseSubmitBehavior="False" Width="43px" Font-Names="Segoe UI Emoji,Apple Color Emoji,Noto Color Emoji" />
            </p>
        <% } %>
        <p>
            &nbsp;</p>
        <p>
            <asp:Button ID="btnRegistarse" runat="server" ClientIDMode="Static" Height="58px"
                Text="<%$ Resources:TextosWeb, Registrarse %>" Width="215px" OnClick="btnRegistrarse_Click" />        </p>
        <p>
            &nbsp;</p>
        <p>
            <asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, RegistroPreguntaAcceso %>" /> <asp:HyperLink ID="LinkAcceso" runat="server" NavigateUrl="~/Pages/Usuarios/Acceso.aspx" Text="<%$ Resources:TextosWeb, RegistroEnlaceAcceso %>" />
        </p>
        <p>
            &nbsp;</p>
        <p>&nbsp;</p>
    </main>
</asp:Content>
