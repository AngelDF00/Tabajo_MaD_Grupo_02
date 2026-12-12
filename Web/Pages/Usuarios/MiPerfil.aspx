<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MiPerfil.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios.MiPerfil"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="ContenidoMiPerfil" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h1><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, MenuMiPerfil %>" /></h1>
        <p>
            <asp:Label ID="lblCambioExitoso" runat="server" ForeColor="Green" EnableViewState="False"></asp:Label>
        </p>
        <p>&nbsp;<asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Usuario %>" />:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblLogin" runat="server"></asp:Label>
        </p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Nombre %>" />:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblNombre" runat="server"></asp:Label>
        </p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Apellidos %>" />:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblApellidos" runat="server"></asp:Label>
        </p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Correo %>" />:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblCorreo" runat="server"></asp:Label>
        </p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Idioma %>" />:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblIdioma" runat="server"></asp:Label>
        </p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Pais %>" />:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblPais" runat="server"></asp:Label>
        </p>
        <p>&nbsp;</p>
        <p>
            <a href="EditarPerfil.aspx"><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, EditarPerfil %>" /></a>
        </p>
        <p id="enlaceCambiarContrasena" runat="server" visible="false">
            <asp:HyperLink runat="server" NavigateUrl="~/Pages/Usuarios/CambiarContrasena.aspx" Text="<%$ Resources:TextosWeb, CambiarContrasena %>" />
        </p>
        <p>
            <asp:Button ID="btnCerrarSesion" runat="server" Text="<%$ Resources:TextosWeb, CerrarSesion %>" OnClick="btnCerrarSesion_Click" Height="45px" Width="280px" />
        </p>
    </main>
</asp:Content>
