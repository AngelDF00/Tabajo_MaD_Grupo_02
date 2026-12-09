<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CambiarContrasena.aspx.cs"
    Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios.CambiarContrasena"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="CabeceraCambiarContrasena" ContentPlaceHolderID="head" runat="server">
    <script>
        function alternarContrasena(boton, idCampo) {
            const campo = document.getElementById(idCampo);
            const mostrar = campo.type === "password";
            campo.type = mostrar ? "text" : "password";
            boton.value = mostrar ? boton.dataset.textoOcultar : boton.dataset.textoMostrar;
            return false;
        }
    </script>
</asp:Content>

<asp:Content ID="ContenidoCambiarContrasena" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        <h1><asp:Literal runat="server" Mode="Encode" Text="<%$ Resources:TextosWeb, CambiarContrasena %>" /></h1>
        <p>&nbsp;</p>
        <p>
        <asp:Label ID="Label1" runat="server" Text="<%$ Resources:TextosWeb, ContrasenaActual %>"></asp:Label>
        </p>
        <p>
        <asp:TextBox ID="TxtContrasenaActual" runat="server" Height="30px" style="margin-bottom: 0px" ClientIDMode="Static" TextMode="Password" Width="280px"></asp:TextBox>
        <asp:Button ID="btnVerContrasena1" runat="server" CausesValidation="False" Height="41px" OnClientClick="return alternarContrasena(this, 'TxtContrasenaActual');" Text="<%$ Resources:TextosWeb, VerContrasena %>" UseSubmitBehavior="False" Width="150px" />
        </p>
        <p>&nbsp;</p>
        <p>
        <asp:Label ID="Label2" runat="server" Text="<%$ Resources:TextosWeb, ContrasenaNueva %>"></asp:Label>
        </p>
        <p>
        <asp:TextBox ID="TxtContrasenaNueva" runat="server" Height="30px" MaxLength="30" style="margin-bottom: 0px" ClientIDMode="Static" TextMode="Password" Width="280px"></asp:TextBox>
        <asp:Button ID="btnVerContrasena0" runat="server" CausesValidation="False" Height="41px" OnClientClick="return alternarContrasena(this, 'TxtContrasenaNueva');" Text="<%$ Resources:TextosWeb, VerContrasena %>" UseSubmitBehavior="False" Width="150px" />
        </p>
        <p>
        <asp:Label ID="Label3" runat="server" Text="<%$ Resources:TextosWeb, ConfirmarContrasena %>"></asp:Label>
        </p>
        <p>
        <asp:TextBox ID="TxtConfirmarContrasena" runat="server" Height="30px" MaxLength="30" ClientIDMode="Static" TextMode="Password" Width="280px"></asp:TextBox>
        <asp:Button ID="btnVerContrasena" runat="server" CausesValidation="False" Height="41px" OnClientClick="return alternarContrasena(this, 'TxtConfirmarContrasena');" Text="<%$ Resources:TextosWeb, VerContrasena %>" UseSubmitBehavior="False" Width="150px" />
        </p>
        <p>&nbsp;</p>
        <p>
        <asp:Label ID="LblErrorContrasena" runat="server" ForeColor="Red"></asp:Label>
        </p>
        <p>
        <asp:Button ID="BtnGuardarContrasena" OnClick="BtnGuardarContrasena_Click" runat="server" Height="45px" Text="<%$ Resources:TextosWeb, Guardar %>" Width="280px" />
        </p>
    </main>
</asp:Content>
