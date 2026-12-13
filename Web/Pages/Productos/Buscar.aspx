<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Buscar.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Productos.Buscar" MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, BuscarTituloPagina %>" %>

<asp:Content ID="CabeceraPagina" ContentPlaceHolderID="head" runat="server">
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
</asp:Content>

<asp:Content ID="ContenidoPagina" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h2><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, MenuBuscarProductos %>" /></h2>
    </main>

    <asp:TextBox ID="txtBuscar" runat="server" />
    <asp:Button
        ID="btnBuscar"
        runat="server"
        Text="🔍" ToolTip="<%$ Resources:TextosWeb, MenuBuscarProductos %>"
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
                    DataField="FechaAlta" DataFormatString="{0:g}"
                    HeaderText="<%$ Resources:TextosWeb, FechaAlta %>" />

                <asp:TemplateField HeaderText="<%$ Resources:TextosWeb, Vendedor %>">
                    <ItemTemplate>
                        <asp:HyperLink
                            ID="lnkPerfilVendedor"
                            runat="server"
                            Text='<%# Server.HtmlEncode(Convert.ToString(Eval("SeudonimoVendedor"))) %>'
                            NavigateUrl='<%# "~/Pages/Vendedores/Perfil.aspx?vendedorId=" + Eval("VendedorId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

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
                            Text="<%$ Resources:TextosWeb, Comentar %>"
                            Visible='<%# !EsVendedorDelProducto((long)Eval("VendedorId")) %>'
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
                            Text="<%$ Resources:TextosWeb, VerComentarios %>"
                            CausesValidation="false"
                            Visible='<%# Convert.ToBoolean(Eval("tieneComentarios")) %>'
                            PostBackUrl='<%# "~/Pages/Comentarios/ComentariosProducto.aspx?productoId=" + Eval("ProductoId") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField
                    HeaderStyle-HorizontalAlign="Right"
                    ItemStyle-HorizontalAlign="Right">
                    <ItemTemplate>
                        <asp:Button
                            ID="btnVerEtiquetas"
                            runat="server"
                            Text="<%$ Resources:TextosWeb, VerEtiquetas %>"
                            CausesValidation="false"
                            Visible='<%# ProductoTieneEtiquetas(Eval("ProductoId")) %>'
                          PostBackUrl='<%# "~/Pages/Comentarios/ComentariosProducto.aspx?productoId=" + Eval("ProductoId") + "&verEtiquetas=1" %>' />
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>

        <div class="paginacion-productos">
            <div>
                <asp:Button
                    ID="btnLeft"
                    runat="server"
                    Text="&lt;" ToolTip="<%$ Resources:TextosWeb, BuscarAnterior %>"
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
                    Text="&gt;" ToolTip="<%$ Resources:TextosWeb, BuscarSiguiente %>"
                    OnClick="btnRight_click" />
            </div>
        </div>
    </div>
</asp:Content>
