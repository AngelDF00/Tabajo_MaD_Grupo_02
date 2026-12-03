<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Valorar.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Vendedores.Valorar"
    MasterPageFile="~/Site.Master" Title="Valorar vendedor | MaD Marketplace" %>

<asp:Content ID="ContenidoValorar" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h1>Valorar vendedor</h1>

        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" EnableViewState="False" />
        <asp:Label ID="lblExito" runat="server" ForeColor="Green" Visible="false" EnableViewState="False" />

        <asp:Panel ID="pnlFormularioValoracion" runat="server">
            <p>
                <strong>Vendedor:</strong>
                <asp:Label ID="lblLoginVendedor" runat="server" />
            </p>
            <p>
                <strong>Producto ID:</strong>
                <asp:Label ID="lblProductoId" runat="server" />
            </p>

            <p>
                <label for="<%= ddlVoto.ClientID %>">Voto (1 a 5):</label><br />
                <asp:DropDownList ID="ddlVoto" runat="server">
                    <asp:ListItem Value="" Text="-- Selecciona un voto --" />
                    <asp:ListItem Value="1" Text="1 - Muy malo" />
                    <asp:ListItem Value="2" Text="2 - Malo" />
                    <asp:ListItem Value="3" Text="3 - Regular" />
                    <asp:ListItem Value="4" Text="4 - Bueno" />
                    <asp:ListItem Value="5" Text="5 - Excelente" />
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvVoto" runat="server"
                    ControlToValidate="ddlVoto"
                    InitialValue=""
                    ErrorMessage="Debes seleccionar un voto entre 1 y 5."
                    ForeColor="Red"
                    Display="Dynamic" />
            </p>

            <p>
                <label for="<%= txtComentario.ClientID %>">Comentario (opcional):</label><br />
                <asp:TextBox ID="txtComentario" runat="server" TextMode="MultiLine" Rows="4" Columns="50" MaxLength="500" />
            </p>

            <p>
                <asp:Button ID="btnEnviarValoracion" runat="server" Text="Enviar valoración" OnClick="btnEnviarValoracion_Click" />
                &nbsp;
                <asp:HyperLink ID="lnkVolverPerfil" runat="server">Volver al perfil del vendedor</asp:HyperLink>
            </p>
        </asp:Panel>
    </main>
</asp:Content>