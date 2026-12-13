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
    <asp:TextBox ID="txtComent" runat="server" height="150px" Width="300px" TextMode="MultiLine" /><br />

    <asp:Button ID="btnConfirmar" runat="server" Text="<%$ Resources:TextosWeb, Confirmar %>" OnClick="BtnConfirmar_click" />

    <br /><br />

    <span style="color: red;" role="alert">
        <asp:Literal ID="litError" runat="server" Mode="Encode" />
    </span>

    <span style="color: green;" role="alert">
        <asp:Literal ID="litConfirmado" runat="server" Mode="Encode" />
    </span>
</asp:Content>
