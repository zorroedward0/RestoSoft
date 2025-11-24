<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RgEmpleado.aspx.cs" Inherits="AppRestoSoft.Vista.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Registro de empleados | Restaurante</title>

    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        .page-wrap { min-height: 100vh; }
        .card-header { background: #1f2937; color: #fff; }
        .brand { font-weight: 700; letter-spacing: .5px; }
        .bg-brand { background: #fef3c7; }
    </style>
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="page-wrap d-flex flex-column">
            <!-- Barra superior -->
            <nav class="navbar navbar-expand-lg bg-white shadow-sm">
                <div class="container-fluid">
                    <span class="navbar-brand brand">Restaurante La Casa</span>
                    <div class="d-flex align-items-center gap-2">
                        <asp:Button ID="btnVolver" runat="server" Text="Volver" CssClass="btn btn-outline-secondary btn-sm" />
                    </div>
                </div>
            </nav>

            <!-- Contenido -->
            <main class="container py-4">
                <div class="row">
                    <div class="col-lg-8 mx-auto">
                        <div class="card shadow-sm">
                            <div class="card-header">
                                <div class="d-flex align-items-center justify-content-between">
                                    <h5 class="mb-0">Registro de empleado</h5>
                                    <span class="badge bg-brand text-dark">Recursos humanos</span>
                                </div>
                            </div>
                            <div class="card-body">
                                <!-- Mensajes -->
                                <asp:ValidationSummary ID="valResumen" runat="server" CssClass="alert alert-warning" HeaderText="Por favor revisa:" />
                                <asp:Label ID="lblMensaje" runat="server" CssClass="alert d-none" />

                                <div class="row g-3">
                                    <div class="col-md-4">
                                        <label for="txtIdEmpleado" class="form-label">ID empleado</label>
                                        <asp:TextBox ID="txtIdEmpleado" runat="server" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="valId" runat="server" ControlToValidate="txtIdEmpleado"
                                            ErrorMessage="El ID es obligatorio." CssClass="text-danger" Display="Dynamic" />
                                    </div>

                                    <div class="col-md-4">
                                        <label for="txtNombre" class="form-label">Nombre</label>
                                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="valNombre" runat="server" ControlToValidate="txtNombre"
                                            ErrorMessage="El nombre es obligatorio." CssClass="text-danger" Display="Dynamic" />
                                    </div>

                                    <div class="col-md-4">
                                        <label for="txtApellido" class="form-label">Apellido</label>
                                        <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="valApellido" runat="server" ControlToValidate="txtApellido"
                                            ErrorMessage="El apellido es obligatorio." CssClass="text-danger" Display="Dynamic" />
                                    </div>

                                    <div class="col-md-6">
                                        <label for="txtUsuario" class="form-label">Usuario</label>
                                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="valUsuario" runat="server" ControlToValidate="txtUsuario"
                                            ErrorMessage="El usuario es obligatorio." CssClass="text-danger" Display="Dynamic" />
                                    </div>

                                    <div class="col-md-6">
                                        <label for="txtContraseña" class="form-label">Contraseña</label>
                                        <asp:TextBox ID="txtContraseña" runat="server" CssClass="form-control" TextMode="Password" />
                                        <asp:RequiredFieldValidator ID="valContraseña" runat="server" ControlToValidate="txtContraseña"
                                            ErrorMessage="La contraseña es obligatoria." CssClass="text-danger" Display="Dynamic" />
                                    </div>

                                    <div class="col-md-6">
                                        <label for="ddlTipo" class="form-label">Tipo de empleado</label>
                                        <asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="Seleccione..." Value="" />
                                            <asp:ListItem Text="Administrador" Value="Administrador" />
                                            <asp:ListItem Text="Cocina" Value="Cocina" />
                                            <asp:ListItem Text="Mesero" Value="Mesero" />
                                            <asp:ListItem Text="Caja" Value="Caja" />
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="valTipo" runat="server" ControlToValidate="ddlTipo" InitialValue=""
                                            ErrorMessage="Selecciona el tipo de empleado." CssClass="text-danger" Display="Dynamic" />
                                    </div>

                                    <div class="col-12 d-flex justify-content-end gap-2 mt-3">
                                        <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary" OnClick="btnLimpiar_Click" CausesValidation="false" />
                                        <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="btn btn-primary" OnClick="btnRegistrar_Click" />
                                    </div>
                                </div>
                            </div>
                            <div class="card-footer text-muted">
                                Los datos se almacenan en la base de datos del restaurante.
                            </div>
                        </div>
                    </div>
                </div>
            </main>

            <!-- Pie -->
            <footer class="mt-auto py-3 bg-white border-top">
                <div class="container text-center text-muted">
                    © 2025 Restaurante La Casa — Gestión de empleados
                </div>
            </footer>
        </div>

        <!-- Bootstrap JS (opcional para componentes interactivos) -->
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
    </form>
</body>
</html>
