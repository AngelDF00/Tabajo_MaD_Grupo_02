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

        <br />

        <asp:GridView
            ID="grvProductos"
            runat="server"
            AutoGenerateColumns="true">

            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Button
                            ID="btnComentar"
                            runat="server"
                            Text="Comentar"
                            CausesValidation="false"
                            PostBackUrl='<%# "~/Pages/Comentarios/Nuevo.aspx?productoId=" + Eval("ProductoId") %>' />

                        <asp:Button
                            ID="btnVerComentarios"
                            runat="server"
                            Text="Ver comentarios"
                            CausesValidation="false"
                            PostBackUrl='<%# "~/ComentariosProducto.aspx?productoId=" + Eval("ProductoId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <asp:Button ID="btnLeft" runat="server" Text="<" OnClick="btnLeft_click" />
        <asp:Button ID="btnRight" runat="server" Text=">" OnClick="btnRight_click" />
        <asp:Literal ID="litPage" runat="server"></asp:Literal>
    </form>
</body>
</html>
