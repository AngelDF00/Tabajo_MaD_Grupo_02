<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ComentariosProducto.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Comentarios.ComentariosProducto" MasterPageFile="~/Site.Master" Title="<%$ Resources:TextosWeb, ComentariosTituloPagina %>" %>

<asp:Content ID="ContenidoPagina" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        .resultados-busqueda {
            display: inline-grid;
            grid-template-columns: max-content;
            max-width: 100%;
            overflow-x: auto;
        }

        .resultados-busqueda > table {
            width: 100%;
        }

        .paginacion-productos {
            display: grid;
            grid-template-columns: minmax(0, 1fr) auto minmax(0, 1fr);
            align-items: center;
            margin-top: 16px;
        }

        .paginacion-productos > :last-child {
            text-align: right;
        }
    </style>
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
        
        <div class="resultados-busqueda">
            <asp:GridView ID="grvComentarios" runat="server" AutoGenerateColumns="false"
                EmptyDataText="<%$ Resources:TextosWeb, ComentariosSinResultados %>">
                <Columns>
                    <asp:BoundField DataField="Texto" HeaderText="<%$ Resources:TextosWeb, Comentario %>" />
                    <asp:BoundField DataField="NombreAutor" HeaderText="<%$ Resources:TextosWeb, Autor %>" />
                    <asp:BoundField DataField="FechaCreacion" HeaderText="<%$ Resources:TextosWeb, Fecha %>"
                        DataFormatString="{0:g}" />
                     <asp:TemplateField
                         HeaderStyle-HorizontalAlign="Right"
                         ItemStyle-HorizontalAlign="Right">
                         <ItemTemplate>
                             <asp:Button
                                 ID="btnEditar"
                                 runat="server"
                                 Text="<%$ Resources:TextosWeb, Editar %>"
                                 CausesValidation="false"
                                 Visible='<%# PuedeEditarComentario(Eval("AutorId")) %>' 
                                 PostBackUrl='<%# "~/Pages/Comentarios/Editar.aspx?comentarioId=" + Eval("ComentarioId") %>' />
                         </ItemTemplate>
                     </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:TextosWeb, ComentarioReportar %>">
                        <ItemTemplate>
                            <asp:Label ID="lblEnRevision" runat="server"
                                Visible='<%# Eval("enRevision") %>'
                                Text='<%$ Resources:TextosWeb, ReportarYaEnRevision %>'
                                ForeColor="OrangeRed" />
                            <asp:HyperLink ID="lnkReportar" runat="server"
                                Visible='<%# PuedeReportarComentario(Eval("AutorId"), Eval("enRevision")) %>'
                                Text="<%$ Resources:TextosWeb, ComentarioReportar %>"
                                NavigateUrl='<%# string.Format("~/Pages/Comentarios/Reportar.aspx?comentarioId={0}&productoId={1}", Eval("ComentarioId"), Request.QueryString["productoId"]) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>

            <div class="paginacion-comentarios">
                <asp:Button
                    ID="btnLeft"
                    runat="server"
                    Text="&lt;"
                    ToolTip="<%$ Resources:TextosWeb, BuscarAnterior %>"
                    OnClick="btnLeft_click"
                    CausesValidation="false" />

                <asp:Literal
                    ID="litPage"
                    runat="server" />

                <asp:Button
                    ID="btnRight"
                    runat="server"
                    Text="&gt;"
                    ToolTip="<%$ Resources:TextosWeb, BuscarSiguiente %>"
                    OnClick="btnRight_click"
                    CausesValidation="false" />
            </div>
        </div>
    </main>
</asp:Content>
