<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Buscar.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Productos.Buscar" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Buscar productos</title>
    <style>
        .resultados-busqueda {
            display: inline-grid;
            grid-template-columns: max-content;
            max-width: 100%;
            overflow-x: auto;
        }

        .resultados-busqueda > table {
            width: 100%;
        }

        .paginacion-productos {
            display: grid;
            grid-template-columns: minmax(0, 1fr) auto minmax(0, 1fr);
            align-items: center;
            margin-top: 16px;
        }

        .paginacion-productos > :last-child {
            text-align: right;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <main>
            <h2>Buscar productos</h2>
        </main>

        <asp:TextBox ID="txtBuscar" runat="server" />
        <asp:Button
            ID="btnBuscar"
            runat="server"
            Text="🔍"
            OnClick="btnBuscar_Click"
            Width="40px" />

        <br />
        <br />

        <asp:Label
            ID="lblSinResultados"
            runat="server"
            Visible="false"
            ForeColor="Red"
            role="status"
            Text="<%$ Resources:TextosWeb, BuscarSinResultados %>" />

        <div class="resultados-busqueda">
            <asp:GridView
                ID="grvProductos"
                runat="server"
                AutoGenerateColumns="false">

                <Columns>
                    <asp:TemplateField HeaderText="<%$ Resources:TextosWeb, Nombre %>">
                        <ItemTemplate>
                            <asp:HyperLink
                                ID="lnkDetalleProducto"
                                runat="server"
                                Text='<%# Server.HtmlEncode(Convert.ToString(Eval("Nombre"))) %>'
                                NavigateUrl='<%# "~/Pages/Productos/Detalle.aspx?productoId=" + Eval("ProductoId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField
                        DataField="FechaAlta"
                        HeaderText="<%$ Resources:TextosWeb, FechaAlta %>" />

                    <asp:BoundField
                        DataField="SeudonimoVendedor"
                        HeaderText="<%$ Resources:TextosWeb, Vendedor %>" />

                    <asp:BoundField
                        DataField="CategoriaNombre"
                        HeaderText="<%$ Resources:TextosWeb, Categoria %>" />

                    <asp:TemplateField
                        HeaderStyle-HorizontalAlign="Right"
                        ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:Button
                                ID="btnComentar"
                                runat="server"
                                Text="Comentar"
                                CausesValidation="false"
                                PostBackUrl='<%# "~/Pages/Comentarios/Nuevo.aspx?productoId=" + Eval("ProductoId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField
                        HeaderStyle-HorizontalAlign="Right"
                        ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <asp:Button
                                ID="btnVerComentarios"
                                runat="server"
                                Text="Ver comentarios"
                                CausesValidation="false"
                                PostBackUrl='<%# "~/Pages/Comentarios/ComentariosProducto.aspx?productoId=" + Eval("ProductoId") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <div class="paginacion-productos">
                <div>
                    <asp:Button
                        ID="btnLeft"
                        runat="server"
                        Text="<"
                        OnClick="btnLeft_click" />
                </div>

                <div>
                    <asp:Literal
                        ID="litPage"
                        runat="server" />
                </div>

                <div>
                    <asp:Button
                        ID="btnRight"
                        runat="server"
                        Text=">"
                        OnClick="btnRight_click" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>
