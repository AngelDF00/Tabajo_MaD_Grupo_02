<%@ Page Title="<%$ Resources:TextosWeb, EtiquetaTituloPagina %>" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="PorEtiqueta.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios.PorEtiqueta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, EtiquetaEncabezado %>" />: <asp:Literal ID="litEtiqueta" runat="server" /></h2>

    <asp:Label ID="lblMensaje" runat="server" Visible="false" EnableViewState="False" />

    <asp:Repeater ID="rptComentarios" runat="server" OnItemDataBound="rptComentarios_ItemDataBound">
        <ItemTemplate>
            <article style="border-bottom: 1px solid #ddd; padding: 10px 0;">
                <p><strong><%#: Eval("Texto") %></strong></p>
                <p>
                    <span>Producto:</span>
                    <asp:HyperLink ID="lnkProducto" runat="server" />
                </p>
                <small>
                    <asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Fecha %>" />: <%#: Eval("FechaCreacion", "{0:g}") %>
                </small>
            </article>
        </ItemTemplate>
    </asp:Repeater>

    <div style="margin-top: 16px;">
        <asp:HyperLink ID="lnkAnterior" runat="server" Text="<%$ Resources:TextosWeb, Anterior %>" Visible="false" />
        &nbsp;&nbsp;
        <asp:HyperLink ID="lnkSiguiente" runat="server" Text="<%$ Resources:TextosWeb, Siguiente %>" Visible="false" />
    </div>
</asp:Content>