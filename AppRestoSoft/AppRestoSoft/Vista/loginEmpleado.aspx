<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="loginEmpleado.aspx.cs" Inherits="AppRestoSoft.Vista.RegisEmpleado" %>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Empleados</title>
    <link rel="icon" type="image/x-icon" href="Logo/iconLogin.png" />

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.4/font/bootstrap-icons.css" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <style>
        body {
            background: #111;
            color: white;
            height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .login-box {
            background: #1c1c1c;
            padding: 35px;
            border-radius: 15px;
            width: 400px;
            box-shadow: 0px 0px 25px rgba(255, 255, 255, 0.1);
        }

        .login-box h3 {
            margin-bottom: 20px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="login-box text-center">
            <i class="bi bi-person-circle display-1"></i>
            <h3 class="mt-2">Iniciar Sesión</h3>

            <div class="mb-3 text-start">
                <asp:Label ID="LblUsuario" runat="server" Text="Usuario" AssociatedControlID="txtUsuario" CssClass="form-label"></asp:Label>
                <div class="input-group">
                    <span class="input-group-text"><i class="bi bi-person"></i></span>
                    <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Digite Email" TextMode="Email"></asp:TextBox>
                </div>
            </div>

            <div class="mb-3 text-start">
                <asp:Label ID="lblPass" runat="server" Text="Contraseña" AssociatedControlID="txtContraseñaLogin" CssClass="form-label"></asp:Label>
                <div class="input-group">
                    <span class="input-group-text"><i class="bi bi-lock"></i></span>
                    <asp:TextBox ID="txtContraseñaLogin" runat="server" CssClass="form-control" placeholder="Digite Contraseña" TextMode="Password"></asp:TextBox>
                </div>
            </div>

            <div class="d-grid">
                <asp:Button ID="btnLogearse" runat="server" Text="Iniciar Sesión"
                    OnClick="btnIngreso" CssClass="btn btn-dark text-white" />
            </div>

            <asp:Label ID="lblMensaje2" runat="server" Text="" CssClass="text-danger mt-2 d-block"></asp:Label>
        </div>

    </form>
</body>
</html>