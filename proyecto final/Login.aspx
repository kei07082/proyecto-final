<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="proyecto_final.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>BancoUH - Iniciar sesión</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>BancoUH</h1>
            <h2>Inicio de sesión</h2>

            <p>Correo electrónico:</p>
            <asp:TextBox ID="txtCorreo" runat="server"></asp:TextBox>

            <p>Contraseña:</p>
            <asp:TextBox ID="txtContrasena" runat="server"
                TextMode="Password"></asp:TextBox>

            <br /><br />

            <asp:Button ID="btnIngresar" runat="server"
                Text="Ingresar" OnClick="btnIngresar_Click" />

            <br /><br />

            <asp:Label ID="lblMensaje" runat="server"
                ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
