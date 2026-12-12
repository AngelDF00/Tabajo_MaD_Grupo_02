<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.WebForm1"
    MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, InicioTituloPagina %>" %>

<asp:Content ID="ContenidoInicio" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h1>MaD Marketplace</h1>

        <br />

        <asp:Button ID="btnPresentacion" runat="server"
            OnClick="Button1_Click" Text="<%$ Resources:TextosWeb, InicioConocerAplicacion %>" />

        <br />

        <br />
        <asp:Label ID="lblPresentacion" runat="server" />
    </main>
</asp:Content>
