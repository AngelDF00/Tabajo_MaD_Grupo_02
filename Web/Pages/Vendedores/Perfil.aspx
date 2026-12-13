<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Perfil.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Vendedores.Perfil"
    MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, VendedorPerfilTituloPagina %>" %>

<asp:Content ID="CabeceraPerfil" ContentPlaceHolderID="head" runat="server">
    <style>
        .lista-valoraciones {
            width: fit-content;
            max-width: 100%;
            overflow-wrap: anywhere;
        }

        .paginacion-valoraciones {
            display: grid;
            grid-template-columns: minmax(0, 1fr) auto minmax(0, 1fr);
            align-items: center;
            margin-top: 16px;
        }

        .paginacion-valoraciones > :last-child {
            text-align: right;
        }
    </style>
</asp:Content>

<asp:Content ID="ContenidoPerfil" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="scriptValoraciones" runat="server" />
    <main>
        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" />
        <asp:Label ID="lblExito" runat="server" ForeColor="Green" Visible="false" EnableViewState="False" role="status" />

        <asp:Panel ID="pnlPerfil" runat="server">
            <p id="enlaceVolverProducto" runat="server" visible="false">
                <asp:HyperLink ID="lnkVolverProducto" runat="server"
                    Text="<%$ Resources:TextosWeb, VolverAlProducto %>" />
            </p>
            <h1>
                <asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, VendedorPerfilDe %>" /> <asp:Label ID="lblLoginVendedor" runat="server" />
            </h1>

            <section>
                <h2><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, VendedorResumen %>" /></h2>
                <p>
                    <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, VendedorTotalValoraciones %>" />:</strong>
                    <asp:Label ID="lblTotalValoraciones" runat="server" />
                </p>
                <p>
                    <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, VendedorMedia %>" />:</strong>
                    <asp:Label ID="lblMediaValoraciones" runat="server" />
                </p>
                <p>
                    <asp:HyperLink ID="lnkValorarProducto" runat="server" Visible="false" Text="<%$ Resources:TextosWeb, VendedorValorarEste %>" />
                </p>
                <p>
                    <asp:HyperLink ID="lnkVerTodasValoraciones" runat="server" Visible="false" Text="<%$ Resources:TextosWeb, VendedorVerTodasValoraciones %>" />
                </p>
            </section>

            <asp:Panel ID="pnlValoraciones" runat="server" Visible="false">
                <section id="valoraciones">
                    <h2><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, VendedorValoracionesRecibidas %>" /></h2>

                <asp:UpdatePanel ID="actualizarValoraciones" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="lista-valoraciones" aria-live="polite">
                            <asp:Label ID="lblErrorValoraciones" runat="server" Visible="false"
                                ForeColor="Red" Text="<%$ Resources:TextosWeb, VendedorErrorValoraciones %>" />
                            <asp:Label ID="lblSinValoraciones" runat="server" Visible="false"
                                Text="<%$ Resources:TextosWeb, VendedorSinValoraciones %>" />

                            <asp:Repeater ID="rptValoraciones" runat="server">
                                <HeaderTemplate>
                                    <ul>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <li>
                                        <div>
                                            <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Autor %>" />:</strong> <%#: Eval("Usuario.Login") %> |
                                            <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Voto %>" />:</strong> <%#: Eval("Voto") %> / 5 |
                                            <strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Fecha %>" />:</strong> <%#: Eval("FechaCreacion", "{0:g}") %>
                                        </div>
                                        <p>
                                            <%#: Eval("Comentario") %>
                                        </p>
                                    </li>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </ul>
                                </FooterTemplate>
                            </asp:Repeater>

                            <asp:Panel ID="pnlPaginacion" runat="server" CssClass="paginacion-valoraciones" Visible="false">
                                <div>
                                    <asp:Button ID="btnPaginaAnterior" runat="server" Text="&lt;"
                                        ToolTip="<%$ Resources:TextosWeb, Anterior %>"
                                        CausesValidation="false" CommandArgument="-1" OnCommand="CambiarPagina" />
                                </div>
                                <div><asp:Literal ID="litPagina" runat="server" Mode="Encode" /></div>
                                <div>
                                    <asp:Button ID="btnPaginaSiguiente" runat="server" Text="&gt;"
                                        ToolTip="<%$ Resources:TextosWeb, Siguiente %>"
                                        CausesValidation="false" CommandArgument="1" OnCommand="CambiarPagina" />
                                </div>
                            </asp:Panel>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </section>
        </asp:Panel>
        </asp:Panel>
    </main>
</asp:Content>