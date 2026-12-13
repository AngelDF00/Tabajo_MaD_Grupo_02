<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Nuevo.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios.Nuevo" MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, ComentarioCrearTituloPagina %>" %>

<asp:Content ID="ContenidoPagina" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <p>
            <asp:HyperLink ID="lnkVolverComentarios" runat="server" Visible="false"
                Text="<%$ Resources:TextosWeb, VolverAComentarios %>" />
        </p>
        <h2><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, ComentarioCrear %>" /></h2>
    </main>

    <asp:Panel ID="pnlFormularioComentario" runat="server">
        <asp:Label ID="lblComent" runat="server" AssociatedControlID="txtComent" Text="<%$ Resources:TextosWeb, Comentario %>"></asp:Label><br />
        <asp:TextBox ID="txtComent" runat="server" height="150px" Width="300px" TextMode="MultiLine" /><br />
    <asp:Label ID="lblComent" runat="server" AssociatedControlID="txtComent" Text="<%$ Resources:TextosWeb, Comentario %>"></asp:Label><br />
    <asp:TextBox ID="txtComent" runat="server" height="150px" Width="300px" TextMode="MultiLine" /><br /><br />

    <asp:Panel ID="pnlEtiquetasExistentes" runat="server" Visible="false">
        <asp:Label ID="lblEtiquetasExistentes" runat="server" AssociatedControlID="cblEtiquetasExistentes"
            Text="<%$ Resources:TextosWeb, EtiquetasExistentes %>" /><br />
        <asp:CheckBoxList ID="cblEtiquetasExistentes" runat="server" RepeatDirection="Horizontal" RepeatColumns="4" /><br />
    </asp:Panel>

        <asp:Label ID="lblEtiquetas" runat="server" AssociatedControlID="txtEtiquetas" Text="<%$ Resources:TextosWeb, Etiquetas %>"></asp:Label><br />
        <asp:TextBox ID="txtEtiquetas" runat="server" height="50px" Width="300px" TextMode="MultiLine" /><br />

        <asp:Button ID="btnCreate" runat="server" Text="<%$ Resources:TextosWeb, Comentar %>" OnClick="btnCreate_click" />

        <br /><br />
    </asp:Panel>

    <span style="color: red;" role="alert">
        <asp:Literal ID="litError" runat="server" Mode="Encode" />
    </span>
</asp:Content>
