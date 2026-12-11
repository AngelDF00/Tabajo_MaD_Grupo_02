<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Detalle.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Productos.Detalle"
    MasterPageFile="~/Site.Master" Title="Detalle del producto | MaD Marketplace" %>

<asp:Content ID="ContenidoDetalle" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" />

        <asp:Panel ID="pnlDetalleProducto" runat="server">
            <h1>
                <asp:Label ID="lblNombreProducto" runat="server" />
            </h1>

            <p>
                <strong>Categoría:</strong>
                <asp:Label ID="lblCategoria" runat="server" />
            </p>
            <p>
                <strong>Fecha de alta:</strong>
                <asp:Label ID="lblFechaAlta" runat="server" />
            </p>
            <p>
                <strong>Vendedor:</strong>
                <asp:HyperLink ID="lnkVendedor" runat="server" />
            </p>

            <p>
                <asp:HyperLink ID="lnkVerComentarios" runat="server">
                    Ver y añadir comentarios del producto
                </asp:HyperLink>
                &nbsp;|&nbsp;
                <asp:HyperLink ID="lnkVolverBuscar" runat="server" NavigateUrl="~/Pages/Productos/Buscar.aspx">
                    Volver a buscar
                </asp:HyperLink>
            </p>
        </asp:Panel>
    </main>
</asp:Content>
