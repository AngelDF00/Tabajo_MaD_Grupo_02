<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Detalle.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Productos.Detalle"
    MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, ProductoTituloPagina %>" %>

<asp:Content ID="ContenidoDetalle" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" />

        <asp:Panel ID="pnlDetalleProducto" runat="server">
            <h1>
                <asp:Label ID="lblNombreProducto" runat="server" />
            </h1>

            <p>
                <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Categoria %>" />:</strong>
                <asp:Label ID="lblCategoria" runat="server" />
            </p>
            <p>
                <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, FechaAlta %>" />:</strong>
                <asp:Label ID="lblFechaAlta" runat="server" />
            </p>
            <p>
                <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Vendedor %>" />:</strong>
                <asp:HyperLink ID="lnkVendedor" runat="server" />
            </p>

            <p>
                <asp:HyperLink ID="lnkVerComentarios" runat="server" Text="<%$ Resources:TextosWeb, ProductoVerAnadirComentarios %>" />
                &nbsp;|&nbsp;
                <asp:HyperLink ID="lnkVolverBuscar" runat="server" NavigateUrl="~/Pages/Productos/Buscar.aspx" Text="<%$ Resources:TextosWeb, ProductoVolverBuscar %>" />
            </p>
        </asp:Panel>
    </main>
</asp:Content>
