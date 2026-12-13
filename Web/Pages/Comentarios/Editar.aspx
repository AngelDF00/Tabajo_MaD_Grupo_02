<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Editar.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios.Editar" MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, ComentarioEditarTituloPagina %>" %>

<asp:Content ID="ContenidoPagina" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <p>
            <asp:HyperLink ID="lnkVolverComentarios" runat="server" Visible="false"
                Text="<%$ Resources:TextosWeb, VolverAComentarios %>" />
        </p>
        <h2><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, ComentarioEditar %>" /></h2>
    </main>

    <asp:Label ID="lblComent" runat="server" AssociatedControlID="txtComent" Text="<%$ Resources:TextosWeb, Comentario %>"></asp:Label><br />
    <asp:TextBox ID="txtComent" runat="server" height="150px" Width="300px" TextMode="MultiLine" /><br /><br />

    <asp:Panel ID="pnlEtiquetasExistentes" runat="server" Visible="false">
        <asp:Label ID="lblEtiquetasExistentes" runat="server" AssociatedControlID="cblEtiquetas"
            Text="<%$ Resources:TextosWeb, EtiquetasExistentes %>" /><br />
        <asp:CheckBoxList ID="cblEtiquetas" runat="server" RepeatDirection="Horizontal" RepeatColumns="4" /><br />
    </asp:Panel>

    <asp:Label ID="lblEtiquetasNuevas" runat="server" AssociatedControlID="txtEtiquetasNuevas"
        Text="<%$ Resources:TextosWeb, Etiquetas %>" /><br />
    <asp:TextBox ID="txtEtiquetasNuevas" runat="server" height="50px" Width="300px" TextMode="MultiLine" /><br /><br />

    <asp:Button ID="btnConfirmar" runat="server" Text="<%$ Resources:TextosWeb, Confirmar %>" OnClick="BtnConfirmar_click" />

    <br /><br />

    <span style="color: red;" role="alert">
        <asp:Literal ID="litError" runat="server" Mode="Encode" />
    </span>

    <span style="color: green;" role="alert">
        <asp:Literal ID="litConfirmado" runat="server" Mode="Encode" />
    </span>
</asp:Content>
