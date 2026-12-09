<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditarPerfil.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios.EditarPerfil"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="ContenidoEditarPerfil" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h1><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, EditarPerfil %>" /></h1>
        <p>&nbsp;</p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Nombre %>" />:</p>
        <p>
            <asp:TextBox ID="TxtNombre" runat="server" Width="261px"></asp:TextBox>
        </p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Apellidos %>" />:</p>
        <p>
            <asp:TextBox ID="TxtApellidos" runat="server" Width="261px"></asp:TextBox>
        </p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Correo %>" />:</p>
        <p>
            <asp:TextBox ID="TxtCorreo" runat="server" Width="261px"></asp:TextBox>
        </p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Idioma %>" />:</p>
        <p>
            <asp:TextBox ID="TxtIdioma" runat="server" Width="261px"></asp:TextBox>
        </p>
        <p><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Pais %>" />:</p>
        <p>
            <asp:TextBox ID="TxtPais" runat="server" Width="259px"></asp:TextBox>
        </p>
        <p>
            <asp:Label ID="lblErrorDatos" runat="server" ForeColor="Red"></asp:Label>
        </p>
        <p>
            <asp:Button ID="BtnGuardarDatos" runat="server" OnClick="Button1_Click" Text="<%$ Resources:TextosWeb, Guardar %>" Width="260px" />
        </p>
    </main>
</asp:Content>
