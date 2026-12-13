<%@ Page Title="<%$ Resources:TextosWeb, ComentarioReportarTituloPagina %>" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Reportar.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios.Reportar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>
        <asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, ComentarioReportar %>" />
    </h2>

    <asp:Label ID="lblError" runat="server" Visible="false" EnableViewState="False" ForeColor="Red" />
    <asp:Label ID="lblExito" runat="server" Visible="false" EnableViewState="False" ForeColor="Green" />

    <asp:Panel ID="pnlFormularioReporte" runat="server">
        <p>
            <asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Comentario %>" />:
            <strong><asp:Label ID="lblComentarioId" runat="server" /></strong>
        </p>

        <asp:Panel ID="pnlTextoComentario" runat="server" Visible="false">
            <blockquote style="border-left: 3px solid #ccc; padding-left: 10px; margin: 10px 0;">
                <asp:Label ID="lblTextoComentario" runat="server" />
            </blockquote>
        </asp:Panel>

        <div>
            <asp:Label ID="lblMotivo" runat="server" AssociatedControlID="txtMotivo"
                Text="<%$ Resources:TextosWeb, ReportarMotivoLabel %>" />
            <br />
            <asp:TextBox ID="txtMotivo" runat="server" TextMode="MultiLine" Rows="4" Columns="60" MaxLength="1000" />
            <br />
            <asp:RequiredFieldValidator ID="rfvMotivo" runat="server"
                ControlToValidate="txtMotivo"
                ErrorMessage="<%$ Resources:TextosWeb, ReportarMotivoRequerido %>"
                Display="Dynamic" ForeColor="Red" />
            <asp:RegularExpressionValidator ID="revMotivoLongitud" runat="server"
                ControlToValidate="txtMotivo"
                ValidationExpression="^[\s\S]{1,1000}$"
                ErrorMessage="<%$ Resources:TextosWeb, ReportarMotivoLongitud %>"
                Display="Dynamic" ForeColor="Red" />
        </div>

        <div style="margin-top: 12px;">
            <asp:Button ID="btnEnviarReporte" runat="server"
                Text="<%$ Resources:TextosWeb, ReportarEnviar %>"
                OnClick="btnEnviarReporte_Click" />
            &nbsp;
            <asp:HyperLink ID="lnkVolver" runat="server"
                Text="<%$ Resources:TextosWeb, Volver %>" />
        </div>
    </asp:Panel>

    <div style="margin-top: 12px;">
        <asp:HyperLink ID="lnkVolverFueraPanel" runat="server" Visible="false"
            Text="<%$ Resources:TextosWeb, Volver %>" />
    </div>
</asp:Content>
