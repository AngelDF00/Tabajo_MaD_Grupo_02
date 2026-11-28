<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditarPerfil.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios.EditarPerfil" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Editar perfil</title>
</head>
<body>
    <form id="form1" runat="server">
        <main>
            <h1>Editar perfil</h1>
        <p>&nbsp;</p>
        <p>Nombre:</p>
        <p>
            <asp:TextBox ID="TxtNombre" runat="server" Width="261px"></asp:TextBox>
        </p>
        <p>Apellidos:</p>
        <p>
            <asp:TextBox ID="TxtApellidos" runat="server" Width="261px"></asp:TextBox>
        </p>
        <p>Correo:</p>
        <p>
            <asp:TextBox ID="TxtCorreo" runat="server" Width="261px"></asp:TextBox>
        </p>
        <p>Idioma:</p>
        <p>
            <asp:TextBox ID="TxtIdioma" runat="server" Width="261px"></asp:TextBox>
        </p>
        <p>País:</p>
        <p>
            <asp:TextBox ID="TxtPais" runat="server" Width="259px"></asp:TextBox>
        </p>
        <p>
            <asp:Label ID="lblErrorDatos" runat="server" ForeColor="Red"></asp:Label>
        </p>
        <p>
            <asp:Button ID="BtnGuardarDatos" runat="server" OnClick="Button1_Click" Text="Guardar" Width="260px" />
        </p>
        </main>
    </form>
</body>
</html>
