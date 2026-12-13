<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ComentariosProducto.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios.ComentariosProducto" MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, ComentariosTituloPagina %>" %>

<asp:Content ID="ContenidoPagina" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .lista-comentarios {
            width: fit-content;
            max-width: 100%;
            overflow-wrap: anywhere;
        }

        .lista-comentarios li + li {
            margin-block-start: 0.85em;
        }

        .texto-comentario {
            margin: 0;
            white-space: pre-wrap;
        }

        .datos-comentario {
            display: flex;
            flex-wrap: wrap;
            align-items: baseline;
            gap: 0.2em 0.8em;
            margin-block-start: 0.25em;
            font-size: 0.85em;
        }

        .paginacion-comentarios {
            display: grid;
            grid-template-columns: minmax(0, 1fr) auto minmax(0, 1fr);
            align-items: center;
            margin-top: 16px;
        }

        .paginacion-comentarios > :last-child {
            text-align: right;
        }
    </style>
    <asp:ScriptManager ID="scriptComentarios" runat="server" />
    <main>
        <p>
            <asp:HyperLink ID="lnkVolverProducto" runat="server" Visible="false"
                Text="<%$ Resources:TextosWeb, VolverAlProducto %>" />
        </p>
        <h2><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Comentarios %>" /></h2>
        <p>
            <asp:HyperLink ID="lnkAnadirComentario" runat="server" Visible="false"
                Text="<%$ Resources:TextosWeb, ComentarioAnadir %>"
                Style="display: inline-block; padding: 4px 10px; border: 1px solid ButtonBorder; border-radius: 3px; background: ButtonFace; color: ButtonText; text-decoration: none;" />
        </p>
        <asp:Label ID="lblComentarioCreado" runat="server" ForeColor="Green" Visible="false"
            EnableViewState="False" role="status" Text="<%$ Resources:TextosWeb, ComentarioCreado %>" />
        <asp:Label ID="lblEstado" runat="server" ForeColor="Red" Visible="false"
            Text="<%$ Resources:TextosWeb, ProductoInvalido %>" />
        
        <asp:UpdatePanel ID="actualizarComentarios" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div class="lista-comentarios" aria-live="polite">
                    <asp:Label ID="lblBorrado" runat="server" Visible="false"
                        EnableViewState="False" role="status" />
                    <asp:Label ID="lblSinComentarios" runat="server" Visible="false"
                        Text="<%$ Resources:TextosWeb, ComentariosSinResultados %>" />

                    <asp:Repeater ID="rptComentarios" runat="server">
                        <HeaderTemplate>
                            <ul>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li>
                                <p class="texto-comentario"><%#: Eval("Texto") %></p>
                                <div class="datos-comentario">
                                    <span><strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Autor %>" />:</strong> <%#: Eval("NombreAutor") %></span>
                                    <span><strong><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Fecha %>" />:</strong> <%#: Eval("FechaCreacion", "{0:g}") %></span>
                                    <asp:HyperLink ID="lnkEditar" runat="server" Text="<%$ Resources:TextosWeb, ComentarioEditar %>"
                                        Visible='<%# PuedeEditarComentario(Eval("AutorId"), (bool)Eval("EnRevision")) %>'
                                        NavigateUrl='<%# "~/Pages/Comentarios/Editar.aspx?comentarioId=" + Eval("ComentarioId") %>' />
                                    <asp:Label ID="lblEnRevision" runat="server"
                                        Visible='<%# Eval("enRevision") %>'
                                        Text='<%$ Resources:TextosWeb, ReportarYaEnRevision %>' ForeColor="OrangeRed" />
                                    <asp:HyperLink ID="lnkReportar" runat="server"
                                        Visible='<%# PuedeReportarComentario(Eval("AutorId"), Eval("enRevision")) %>'
                                        Text="<%$ Resources:TextosWeb, ComentarioReportar %>"
                                        NavigateUrl='<%# string.Format("~/Pages/Comentarios/Reportar.aspx?comentarioId={0}&productoId={1}", Eval("ComentarioId"), Request.QueryString["productoId"]) %>' />
                                    <asp:Button ID="btnEliminar" runat="server"
                                        Text="<%$ Resources:TextosWeb, ComentarioEliminar %>"
                                        CausesValidation="false"
                                        CommandArgument='<%# Eval("ComentarioId") %>'
                                        OnCommand="EliminarComentario"
                                        Visible='<%# PuedeEditarComentario(Eval("AutorId"), (bool)Eval("EnRevision")) %>' />
                                </div>
                            </li>
                        </ItemTemplate>
                        <FooterTemplate>
                            </ul>
                        </FooterTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlPaginacion" runat="server" CssClass="paginacion-comentarios" Visible="false">
                        <div>
                            <asp:Button ID="btnLeft" runat="server" Text="&lt;"
                                ToolTip="<%$ Resources:TextosWeb, BuscarAnterior %>"
                                CausesValidation="false" CommandArgument="-1" OnCommand="CambiarPagina" />
                        </div>
                        <div><asp:Literal ID="litPage" runat="server" Mode="Encode" /></div>
                        <div>
                            <asp:Button ID="btnRight" runat="server" Text="&gt;"
                                ToolTip="<%$ Resources:TextosWeb, BuscarSiguiente %>"
                                CausesValidation="false" CommandArgument="1" OnCommand="CambiarPagina" />
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlEtiquetasProducto" runat="server" Visible="false">
                        <h3><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, Etiquetas %>" /></h3>
                        <asp:Repeater ID="rptEtiquetasProducto" runat="server">
                            <HeaderTemplate>
                                <ul>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <li>
                                    <asp:HyperLink ID="lnkEtiqueta" runat="server"
                                        Text='<%# Server.HtmlEncode(Convert.ToString(Eval("Nombre"))) %>'
                                        NavigateUrl='<%# "~/Pages/Comentarios/PorEtiqueta.aspx?etiqueta=" + Server.UrlEncode(Convert.ToString(Eval("Nombre"))) %>' />
                                </li>
                            </ItemTemplate>
                            <FooterTemplate>
                                </ul>
                            </FooterTemplate>
                        </asp:Repeater>
                    </asp:Panel>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnLeft" />
                <asp:AsyncPostBackTrigger ControlID="btnRight" />
            </Triggers>
        </asp:UpdatePanel>
    </main>
</asp:Content>
