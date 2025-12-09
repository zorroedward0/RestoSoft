<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CambioContraseña.aspx.cs" Inherits="AppRestoSoft.Vista.CambioContraseña" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Cambiar Contraseña</title>

    
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />


    <style>
        .fondo-negro {
            background: #1d252e;
            color: #fff;
            border-radius: 10px;
            padding: 30px;
            box-shadow: 0 0 12px rgba(255, 255, 255, 0.1);
        }

        .fondo-negro .form-label {
            color: #fff;
        }

        .input-oscuro {
            background-color: #222;
            border: 1px solid #444;
            color: white;
        }

        .input-oscuro:focus {
            background-color: #1c1c1c;
            border-color: #777;
            color: white;
            box-shadow: none;
        }
        .btn-dark-custom{
        background-color:black;
        color:white;
        font-size:small;
        }
    </style>
</head>

<body class="bg-dark">
    <form id="form1" runat="server">
        <div class="container mt-5">
            <div class="row justify-content-center">
                <div class="col-md-5">

                    <div class="fondo-negro">
                        <h4 class="text-center mb-4 fw-bold">Cambiar Contraseña</h4>

                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <div class="mb-3">
                            <label class="form-label">Contraseña Actual</label>
                            <asp:TextBox ID="txtActual" runat="server" CssClass="form-control input-oscuro" TextMode="Password" required></asp:TextBox>
                        </div>

                     
                        <div class="mb-3">
                            <label class="form-label">Nueva Contraseña</label>
                            <asp:TextBox ID="txtNueva" runat="server" CssClass="form-control input-oscuro" TextMode="Password" required></asp:TextBox>
                        </div>

                        <div class="mb-4">
                            <label class="form-label">Confirmar Nueva Contraseña</label>
                            <asp:TextBox ID="txtConfirmar" runat="server" CssClass="form-control input-oscuro" TextMode="Password" required></asp:TextBox>
                        </div>

                        <asp:Button ID="btnCambiar" runat="server" CssClass="btn btn-dark-custom w-100 py-2 fw-bold" Text="Cambiar Contraseña" OnClick="btnCambiar_Click" />

                    </div>

                </div>
            </div>
        </div>
        
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    </form>
</body>
</html>