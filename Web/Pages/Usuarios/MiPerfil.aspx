<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MiPerfil.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios.MiPerfil"
    MasterPageFile="~/Site.Master" Title="Mi perfil | MaD Marketplace" %>

<asp:Content ID="ContenidoMiPerfil" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h1>Mi perfil</h1>
        <p>
            <asp:Label ID="lblCambioExitoso" runat="server" ForeColor="Green" EnableViewState="False"></asp:Label>
        </p>
        <p>&nbsp;Usuario:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblLogin" runat="server" Text="Label"></asp:Label>
        </p>
        <p>Nombre:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblNombre" runat="server" Text="Label"></asp:Label>
        </p>
        <p>Apellidos:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblApellidos" runat="server" Text="Label"></asp:Label>
        </p>
        <p>Correo:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblCorreo" runat="server" Text="Label"></asp:Label>
        </p>
        <p>Idioma:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblIdioma" runat="server" Text="Label"></asp:Label>
        </p>
        <p>País:&nbsp;&nbsp;&nbsp;
            <asp:Label ID="lblPais" runat="server" Text="Label"></asp:Label>
        </p>
        <p>&nbsp;</p>
        <p>
            <a href="EditarPerfil.aspx">Editar perfil</a>
        </p>
        <p>
            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Pages/Usuarios/CambiarContrasena.aspx">Cambiar Contraseña</asp:HyperLink>
        </p>
        <p>
            <asp:Button ID="btnCerrarSesion" runat="server" Text="Cerrar sesión" OnClick="btnCerrarSesion_Click" Height="45px" Width="280px" />
        </p>
    </main>
</asp:Content>
