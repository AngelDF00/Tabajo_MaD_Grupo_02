<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Valorar.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Vendedores.Valorar"
    MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, ValorarTituloPagina %>" %>

<asp:Content ID="ContenidoValorar" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h1><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, ValorarEncabezado %>" /></h1>

        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" EnableViewState="False" />
        <asp:Label ID="lblExito" runat="server" ForeColor="Green" Visible="false" EnableViewState="False" />

        <asp:Panel ID="pnlFormularioValoracion" runat="server">
            <p>
                <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Vendedor %>" />:</strong>
                <asp:Label ID="lblLoginVendedor" runat="server" />
            </p>
            <p>
                <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, ValorarIdProducto %>" />:</strong>
                <asp:Label ID="lblProductoId" runat="server" />
            </p>

            <p>
                <label for="<%= ddlVoto.ClientID %>"><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, ValorarVotoEscala %>" />:</label><br />
                <asp:DropDownList ID="ddlVoto" runat="server">
                    <asp:ListItem Value="" />
                    <asp:ListItem Value="1" />
                    <asp:ListItem Value="2" />
                    <asp:ListItem Value="3" />
                    <asp:ListItem Value="4" />
                    <asp:ListItem Value="5" />
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvVoto" runat="server"
                    ControlToValidate="ddlVoto"
                    InitialValue=""
                    ErrorMessage="<%$ Resources:TextosWeb, ValorarVotoInvalido %>"
                    ForeColor="Red"
                    Display="Dynamic" />
            </p>

            <p>
                <label for="<%= txtComentario.ClientID %>"><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, ValorarComentarioOpcional %>" />:</label><br />
                <asp:TextBox ID="txtComentario" runat="server" TextMode="MultiLine" Rows="4" Columns="50" MaxLength="500" />
            </p>

            <p>
                <asp:Button ID="btnEnviarValoracion" runat="server" Text="<%$ Resources:TextosWeb, ValorarEnviar %>" OnClick="btnEnviarValoracion_Click" />
                &nbsp;
                <asp:HyperLink ID="lnkVolverPerfil" runat="server" Text="<%$ Resources:TextosWeb, ValorarVolverPerfil %>" />
            </p>
        </asp:Panel>
    </main>
</asp:Content>