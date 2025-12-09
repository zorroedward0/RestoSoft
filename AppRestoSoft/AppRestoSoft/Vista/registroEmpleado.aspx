<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="registroEmpleado.aspx.cs" Inherits="AppRestoSoft.Vista.registroEmpleado" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">


<head runat="server">

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.4/font/bootstrap-icons.css" />

    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="bg-ligth ">

            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title" id="Registrotext">Registrar</h5>
                </div>

                <div class="modal-body">
                    <div class="container d-flex align-items-center justify-content-center">
                        <div class="text-center mb-4">
                            <i class="bi bi-person-circle display-1"></i>
                            <h3 class="mt-2">Registrarse</h3>


                            <asp:Label ID="lblNombre" runat="server" Text="Nombre" AssociatedControlID="txtNombre" CssClass="form-label" />
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Digite Nombre" />
                            </div>


                            <asp:Label ID="lblApellido" runat="server" Text="Apellido" AssociatedControlID="txtApellido" CssClass="form-label" />
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" placeholder="Digite Apellido" />
                            </div>


                            <asp:Label ID="lblDocumento" runat="server" Text="Documento" AssociatedControlID="txtDocumento" CssClass="form-label" />
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-credit-card"></i></span>
                                <asp:TextBox ID="txtDocumento" runat="server" CssClass="form-control" placeholder="Digite Documento" />
                            </div>


                            <asp:Label ID="lblTelefono" runat="server" Text="Teléfono" AssociatedControlID="txtTelefono" CssClass="form-label" />
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-telephone"></i></span>
                                <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" placeholder="Digite Teléfono" />
                            </div>


                            <asp:Label ID="lblEmail" runat="server" Text="Correo" AssociatedControlID="txtEmail" CssClass="form-label" />
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-envelope"></i></span>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Digite Correo" TextMode="Email" />
                            </div>


                            <asp:Label ID="txtContraseña" runat="server" Text="Contraseña" AssociatedControlID="txtContraseña" CssClass="form-label" />
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-lock"></i></span>
                                <asp:TextBox ID="txtContraseñaRegi" runat="server" CssClass="form-control" placeholder="Digite Contraseña" TextMode="Password" />
                            </div>


                            <asp:Label ID="lblEstado" runat="server" Text="Estado" AssociatedControlID="ddlEstado" CssClass="form-label" />
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-toggle-on"></i></span>
                                <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="-- Seleccione estado --" Value="" />
                                    <asp:ListItem Text="Activo" Value="1" />
                                    <asp:ListItem Text="Inactivo" Value="0" />
                                </asp:DropDownList>
                            </div>
                            <asp:Label ID="lblFoto" runat="server" Text="Foto (máx 5MB)" CssClass="form-label" />
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-image"></i></span>
                                <asp:FileUpload ID="fuFoto" runat="server" CssClass="form-control" />
                            </div>


                            <asp:Label ID="lblRol" runat="server" Text="Rol" AssociatedControlID="ddlRol" CssClass="form-label" />
                            <div class="input-group mb-3">
                                <span class="input-group-text"><i class="bi bi-person-badge"></i></span>
                                <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-select" />
                            </div>
                            <div class="d-grid">
                                <div class="d-grid">
                                    <asp:Button ID="btnRegistrar" runat="server" Text="Registrarse"
                                        OnClick="btnRegistrar_Click" CssClass="btn btn-dark text-white" UseSubmitBehavior="false" />
                                </div>

                                <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="text-success"></asp:Label>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>




    </form>
</body>
</html>
