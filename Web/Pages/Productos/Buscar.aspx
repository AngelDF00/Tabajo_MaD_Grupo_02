<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Buscar.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Productos.Buscar" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Buscar productos</title>
</head>
<body>
    <form id="form1" runat="server">
        <main>
            <h2>Buscar productos</h2>
        </main>
        <asp:TextBox ID="txtBuscar" runat="server" />
        <asp:Button ID="btnBuscar" runat="server" Text="🔍" OnClick="btnBuscar_Click" />
        <asp:GridView ID="grvProductos" runat="server" OnSelectedIndexChanged="grvProductos_SelectedIndexChanged1"></asp:GridView>
    </form>
    


    
    
</body>
</html>
