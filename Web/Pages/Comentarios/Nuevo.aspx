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
        </main>

        <asp:Label ID="lblComent" runat="server" for="txtComent" Text="<%$ Resources:TextosWeb, Comentario %>"></asp:Label><br />
        <asp:TextBox ID="txtComent" runat="server" height="150px" Width="300px" TextMode="MultiLine" /><br />

        <asp:Label ID="lblEtiquetas" runat="server" for="txtEtiquetas" Text="<%$ Resources:TextosWeb, Etiquetas %>"></asp:Label><br />
        <asp:TextBox ID="txtEtiquetas" runat="server" height="50px" Width="300px" TextMode="MultiLine" /><br />

        <asp:Button ID="btnCreate" runat="server" Text="<%$ Resources:TextosWeb, Comentar %>" OnClick="btnCreate_click" />

        <br /><br />

        <span style="color: Green;">
            <asp:Literal ID="litCreado" runat="server"></asp:Literal>
        </span>

    </form>
</body>
</html>







