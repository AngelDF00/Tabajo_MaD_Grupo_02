<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Perfil.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Vendedores.Perfil"
    MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, VendedorPerfilTituloPagina %>" %>

<asp:Content ID="ContenidoPerfil" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" />
        <asp:Label ID="lblExito" runat="server" ForeColor="Green" Visible="false" EnableViewState="False" role="status" />

        <asp:Panel ID="pnlPerfil" runat="server">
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

                    <div>
                        <asp:HyperLink ID="lnkPaginaAnterior" runat="server" Visible="false" Text="<%$ Resources:TextosWeb, Anterior %>" />
                        &nbsp;
                        <asp:HyperLink ID="lnkPaginaSiguiente" runat="server" Visible="false" Text="<%$ Resources:TextosWeb, Siguiente %>" />
                    </div>
                </section>
            </asp:Panel>
        </asp:Panel>
    </main>
</asp:Content>