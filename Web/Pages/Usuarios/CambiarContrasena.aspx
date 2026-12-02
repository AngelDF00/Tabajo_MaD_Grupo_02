<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CambiarContrasena.aspx.cs" Inherits="Es.Udc.DotNet.PracticaMAD.Web.Pages.Usuarios.CambiarContrasena" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Cambiar contraseña</title>
    <script>
        function alternarContrasena(boton, idCampo) {
            const campo = document.getElementById(idCampo);
            const mostrar = campo.type === "password";
            campo.type = mostrar ? "text" : "password";
            boton.value = mostrar ? "Ocultar contraseña" : "Ver contraseña";
            return false;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <main>
            <h1>Cambiar contraseña</h1>
        <p>&nbsp;</p>
        <p>
            <asp:Label ID="Label1" runat="server" Text="Contraseña Actual"></asp:Label>
        </p>
        <p>
            <asp:TextBox ID="TxtContrasenaActual" runat="server" Height="30px" style="margin-bottom: 0px" ClientIDMode="Static" TextMode="Password" Width="280px"></asp:TextBox>
            <asp:Button ID="btnVerContrasena1" runat="server" CausesValidation="False" Height="41px" OnClientClick="return alternarContrasena(this, 'TxtContrasenaActual');" Text="Ver contraseña" UseSubmitBehavior="False" Width="150px" />
        </p>
        <p>&nbsp;</p>
        <p>
            <asp:Label ID="Label2" runat="server" Text="Nueva Contraseña"></asp:Label>
        </p>
        <p>
            <asp:TextBox ID="TxtContrasenaNueva" runat="server" Height="30px" MaxLength="30" style="margin-bottom: 0px" ClientIDMode="Static" TextMode="Password" Width="280px"></asp:TextBox>
            <asp:Button ID="btnVerContrasena0" runat="server" CausesValidation="False" Height="41px" OnClientClick="return alternarContrasena(this, 'TxtContrasenaNueva');" Text="Ver contraseña" UseSubmitBehavior="False" Width="150px" />
        </p>
        <p>
            <asp:Label ID="Label3" runat="server" Text="Confirmar Contraseña"></asp:Label>
        </p>
        <p>
            <asp:TextBox ID="TxtConfirmarContrasena" runat="server" Height="30px" MaxLength="30" ClientIDMode="Static" TextMode="Password" Width="280px"></asp:TextBox>
            <asp:Button ID="btnVerContrasena" runat="server" CausesValidation="False" Height="41px" OnClientClick="return alternarContrasena(this, 'TxtConfirmarContrasena');" Text="Ver contraseña" UseSubmitBehavior="False" Width="150px" />
        </p>
        <p>&nbsp;</p>
        <p>
            <asp:Label ID="LblErrorContrasena" runat="server" ForeColor="Red"></asp:Label>
        </p>
        <p>
            <asp:Button ID="BtnGuardarContrasena" OnClick="BtnGuardarContrasena_Click" runat="server" Height="45px" Text="Guardar" Width="280px" />
        </p>
        <p>&nbsp;</p>
        <p>&nbsp;</p>
        <p>&nbsp;</p>
        </main>
    </form>
</body>
</html>
