<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="Acceso.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios.Acceso"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="CabeceraAcceso" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function alternarContrasena(boton) {
            const campo = document.getElementById("txtContrasena");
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

<asp:Content ID="ContenidoAcceso" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h1><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, AccesoEncabezado %>" /></h1>
        <p>
            <asp:Label ID="lblReg" runat="server" ForeColor="Green"></asp:Label>
        </p>
        <p>
            <asp:Label ID="Label3" runat="server" Text="<%$ Resources:TextosWeb, Usuario %>"></asp:Label>
        </p>
        <p>
            <asp:TextBox ID="txtLogin" runat="server" Height="37px" OnTextChanged="txtLogin_TextChanged" Width="346px"></asp:TextBox>
        </p>
        <p>
            <asp:Label ID="Label2" runat="server" Text="<%$ Resources:TextosWeb, Contrasena %>"></asp:Label>
        </p>
        <p>
            <asp:TextBox ID="txtContrasena" runat="server" Height="37px" TextMode="Password" Width="345px" ClientIDMode="Static"></asp:TextBox>
            <asp:Button ID="btnVerContrasena" runat="server" CausesValidation="False" Height="60px" OnClientClick="alternarContrasena(this); return false;" Text="👁️" UseSubmitBehavior="False" Width="60px" Font-Names="Segoe UI Emoji,Apple Color Emoji,Noto Color Emoji" />
        </p>
        <p>
            <asp:CheckBox ID="Recuerdame" runat="server" OnCheckedChanged="CheckBox1_CheckedChanged" Text="<%$ Resources:TextosWeb, AccesoRecuerdame %>" />
        </p>
        <p>
            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
        </p>
        <p>
            <asp:Button ID="btnAcceder" runat="server" ClientIDMode="Static" Height="58px" Text="<%$ Resources:TextosWeb, MenuAcceder %>" Width="215px" OnClick="btnAcceder_Click" />
        </p>
        <% if (!string.IsNullOrWhiteSpace(GoogleClientId)) { %>
            <div id="botonAccesoGoogle" data-google-button="signin_with" data-submit="btnAcceder"
                 data-client-id="<%= Server.HtmlEncode(GoogleClientId) %>"
                 data-nonce="<%= Server.HtmlEncode(ObtenerNonceGoogle()) %>"></div>
            <input type="hidden" id="googleCredential" name="googleCredential" />
        <% } %>
        <p>
            <asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, AccesoPreguntaRegistro %>" />&nbsp;&nbsp;&nbsp; <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Pages/Usuarios/Registro.aspx" Text="<%$ Resources:TextosWeb, Registrarse %>" />
        </p>
    </main>
</asp:Content>
