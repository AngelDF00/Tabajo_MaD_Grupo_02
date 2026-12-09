<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Nuevo.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios.Nuevo" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Crear comentario</title>
</head>
<body>
    <form id="form1" runat="server">
        <main>
            <h2>Crear comentario</h2>
            <asp:TextBox ID="txtComent" runat="server" height="150px" Width="300px" TextMode="MultiLine" /><br />
            <asp:Button ID="btnCreate" runat="server" Text="Comentar" OnClick="btnCreate_click" />
        </main>
    </form>
</body>
</html>
