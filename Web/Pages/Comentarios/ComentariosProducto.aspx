<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ComentariosProducto.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios.ComentariosProducto" MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, ComentariosTituloPagina %>" %>

<asp:Content ID="ContenidoPagina" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <p>
            <asp:HyperLink ID="lnkVolverProducto" runat="server" Visible="false"
                Text="<%$ Resources:TextosWeb, VolverAlProducto %>" />
        </p>
        <h2><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Comentarios %>" /></h2>
        <p>
            <asp:HyperLink ID="lnkAnadirComentario" runat="server" Visible="false"
                Text="<%$ Resources:TextosWeb, ComentarioAnadir %>"
                Style="display: inline-block; padding: 4px 10px; border: 1px solid ButtonBorder; border-radius: 3px; background: ButtonFace; color: ButtonText; text-decoration: none;" />
        </p>
        <asp:Label ID="lblComentarioCreado" runat="server" ForeColor="Green" Visible="false"
            EnableViewState="False" role="status" Text="<%$ Resources:TextosWeb, ComentarioCreado %>" />
        <asp:Label ID="lblEstado" runat="server" ForeColor="Red" Visible="false"
            Text="<%$ Resources:TextosWeb, ProductoInvalido %>" />
        <asp:GridView ID="grvComentarios" runat="server" AutoGenerateColumns="false"
            EmptyDataText="<%$ Resources:TextosWeb, ComentariosSinResultados %>">
            <Columns>
                <asp:BoundField DataField="Texto" HeaderText="<%$ Resources:TextosWeb, Comentario %>" />
                <asp:BoundField DataField="NombreAutor" HeaderText="<%$ Resources:TextosWeb, Autor %>" />
                <asp:BoundField DataField="FechaCreacion" HeaderText="<%$ Resources:TextosWeb, Fecha %>"
                    DataFormatString="{0:g}" />
            </Columns>
        </asp:GridView>
    </main>
</asp:Content>

