<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="loginEmpleado.aspx.cs" Inherits="AppRestoSoft.Vista.RegisEmpleado" %>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registro de Empleados</title>


    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.4/font/bootstrap-icons.css" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">

        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="container mt-4">
            <h2 class="mb-3">Registro de Empleados</h2>



            <button type="button" class="btn btn-dark" data-bs-toggle="modal" data-bs-target="#login">
                Login
            </button>


        </div>


        <!-- MODAL LOGIN -->
        <div class="modal fade" id="login" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog" role="document">
                <div class="modal-content">

                    <div class="modal-body">
                        <div class="container d-flex align-items-center justify-content-center">
                            <div class="text-center mb-4">
                                <i class="bi bi-person-circle display-1"></i>
                                <h3 class="mt-2">Iniciar Sesión</h3>

                                <div class="mb-3">
                                    <asp:Label ID="LblUsuario" runat="server" Text="Usuario" AssociatedControlID="txtUsuario" CssClass="form-label"></asp:Label>
                                    <div class="input-group">
                                        <span class="input-group-text"><i class="bi bi-person"></i></span>
                                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Digite Email" TextMode="Email"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="mb-3">
                                    <asp:Label ID="txtContraseña" runat="server" Text="Contraseña" AssociatedControlID="txtContraseña" CssClass="form-label"></asp:Label>
                                    <div class="input-group">
                                        <span class="input-group-text"><i class="bi bi-lock"></i></span>
                                        <asp:TextBox ID="txtContraseñaLogin" runat="server" CssClass="form-control" placeholder="Digite Contraseña" TextMode="Password"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="d-grid">
                                    <asp:Button ID="btnLogearse" runat="server" Text="Iniciar Sesión"
                                        OnClick="btnIngreso" CssClass="btn btn-dark text-white" UseSubmitBehavior="false" />
                                </div>

                                <asp:Label ID="lblMensaje2" runat="server" Text="" CssClass="text-danger"></asp:Label>

                            </div>
                        </div>
                    </div>

                    <div class="modal-footer">
                        <asp:Button ID="Cerrar1" runat="server" Text="Cerrar" CssClass="btn btn-secondary" data-bs-dismiss="modal" UseSubmitBehavior="false" />
                    </div>

                </div>
            </div>
        </div>



    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
