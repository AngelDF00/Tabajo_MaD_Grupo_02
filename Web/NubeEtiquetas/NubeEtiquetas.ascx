<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="NubeEtiquetas.ascx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.NubeEtiquetas.NubeEtiquetas" %>

<aside aria-label="Nube de etiquetas" style="margin-top: 24px; padding-top: 12px; border-top: 1px solid #ccc;">
    <h3>Nube de etiquetas</h3>

    <asp:Label ID="lblSinEtiquetas" runat="server" Visible="false" EnableViewState="False"
        Text="No hay etiquetas disponibles todavía." />

    <asp:Repeater ID="rptEtiquetas" runat="server" OnItemDataBound="rptEtiquetas_ItemDataBound">
        <ItemTemplate>
            <asp:HyperLink ID="lnkEtiqueta" runat="server" Style="margin-right: 10px; text-decoration: none;" />
        </ItemTemplate>
    </asp:Repeater>
</aside>