<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Principal.aspx.cs" Inherits="AppRestoSoft.Vista.Principal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Restaurante</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="\vista\css\styles.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg px-3">
            <div class="container-fluid d-flex align-items-center justify-content-between">
                <div class="dropdown">
                    <button class="btn btn-white" type="button" id="dropdownOpciones" data-bs-toggle="dropdown" aria-expanded="false">
                        <i class="bi bi-filter-left fs-1"></i>
                    </button>
                    <ul class="dropdown-menu" aria-labelledby="dropdownOpciones">
                        <h5>OPCIONES</h5>
                    </ul>
                </div>
                <div class="mx-auto">
                    <asp:Label runat="server" CssClass="text-center fw-bold d-block" Style="font-size: 2rem;">Restaurante</asp:Label>
                </div>
                <div class="d-flex align-items-center gap-2">
                    <div class="dropdown">
                        <button class="btn btn-white" type="button" id="dropdownPerfil" data-bs-toggle="dropdown" aria-expanded="false">
                            <i class="bi bi-person-fill fs-4"></i>
                        </button>
                        <ul class="dropdown-menu dropdown-menu-end" aria-labelledby="dropdownPerfil">
                            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="text-dark dropdown-item" data-bd-target="#Login" OnClientClick="var Login = new bootstrap.Modal(document.getElementById('Login')); Login.show(); return false;" />
                            <asp:Button ID="btnRegister" runat="server" Text="Registrar" CssClass="text-dark dropdown-item" data-bd-target="#Registrar" OnClientClick="var Registrar = new bootstrap.Modal(document.getElementById('Registrar')); Registrar.show(); return false;" />
                            <asp:Button ID="btnSesion" runat="server" Text="Cerrar Sesión" CssClass="text-dark dropdown-item" OnClick="btnSesion_Click" />
                        </ul>
                    </div>
                    <button class="btn rounded text-dark" style="background-color: #e0e0e0;" type="button">
                        Reserva     <img src="Imagenes/Mesa.png" alt="Mesa" style="width: 24px; height: 24px; margin-right: 5px;" /></button>
                </div>

                <div class="modal fade" id="Login" tabindex="-1" role="dialog" aria-labelledby="Iniciotext" aria-hidden="true">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="Iniciotext">Login</h5>
                            </div>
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
                                            <div class="mb-3">
                                                <asp:Label ID="LblContraseña" runat="server" Text="Contraseña" AssociatedControlID="txtContraseña" CssClass="form-label"></asp:Label>
                                                <div class="input-group">
                                                    <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                    <asp:TextBox ID="txtContraseña" runat="server" CssClass="form-control" placeholder="Digite Contraseña" TextMode="Password"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="d-grid">
                                                <asp:Button ID="btnLogearse" runat="server" Text="Iniciar Sesion" OnClick="btnIngreso" CssClass="btn btn-dark text-white" UseSubmitBehavior="false" /><br />
                                            </div>


                                            <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>

                                        </div>

                                    </div>
                                </div>

                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="Cerrar1" runat="server" Text="Cerrar" class="btn btn-secondary" data-bs-dismiss="modal" />

                            </div>
                        </div>
                    </div>

                </div>
                <div class="modal fade" id="Registrar" tabindex="-1" role="dialog" aria-labelledby="Registrotext" aria-hidden="true">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="Registrotext">Registrar</h5>
                            </div>
                            <div class="modal-body">
                                <div class="container d-flex align-items-center justify-content-center">
                                    <div class="text-center mb-4">
                                        <i class="bi bi-person-circle display-1 "></i>
                                        <h3 class="mt-2">Registrarse</h3>
                                        <div class="mb-3">
                                            <asp:Label ID="lblNombre" runat="server" Text="Nombre" AssociatedControlID="txtNombre" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Digite Nombre"></asp:TextBox>
                                            </div>
                                            <asp:Label ID="lblApellido" runat="server" Text="Apellido" AssociatedControlID="txtApellido" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" placeholder="Digite Apellido"></asp:TextBox>
                                            </div>
                                            <asp:Label ID="lblTelefono" runat="server" Text="Telefono" AssociatedControlID="txtTelefono" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" placeholder="Digite Telefono"></asp:TextBox>
                                            </div>
                                            <asp:Label ID="lblCorreo" runat="server" Text="Correo" AssociatedControlID="txtCorreo" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" placeholder="Digite Correo" TextMode="Email"></asp:TextBox>
                                            </div>
                                            <asp:Label ID="lblContraseñaR" runat="server" Text="Contraseña" AssociatedControlID="txtContraseñaR" CssClass="form-label"></asp:Label>
                                            <div class="input-group">
                                                <span class="input-group-text"><i class="bi bi-person"></i></span>
                                                <asp:TextBox ID="txtContraseñaR" runat="server" CssClass="form-control" placeholder="Digite Contraseña" TextMode="Password"></asp:TextBox>
                                            </div>

                                            <div class="d-grid">
                                                <asp:Button ID="btnRegistrar" runat="server" Text="Registrarse" OnClick="btnRegistro_Click" CssClass="btn btn-dark text-white" UseSubmitBehavior="false" /><br />
                                             
                                            </div>
                                            


                                            <asp:Label ID="lblMensaje2" runat="server" Text=""></asp:Label>

                                        </div>

                                    </div>
                                </div>

                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="Cerrar2" runat="server" Text="Cerrar" class="btn btn-secondary" data-bs-dismiss="modal" />
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </nav>

    </form>


    <section class="container mb-5">
     <div class="row row-cols-1 row-cols-md-3 g-4">
         <asp:Repeater ID="rptPlatos" runat="server">
             <ItemTemplate>
                 <div class="col">
                     <div class="card h-100 principal-cards text-white border border-secondary shadow-sm">
                         <img src='<%# Eval("imagen") ?? "placeholder.jpg" %>'
                             class="card-img-top" alt="Curso"
                             style="object-fit: cover; height: 200px;">

                         <div class="card-body">
                             <h5 class="card-title"><%# Eval("nombrePlato") %></h5>
                             <p><%# Eval("descripcion") %></p>
                             <p>Precio: $<%# Eval("precio") %></p>

                         </div>
                     </div>
                 </div>
             </ItemTemplate>
         </asp:Repeater>
     </div>
 </section>





    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
