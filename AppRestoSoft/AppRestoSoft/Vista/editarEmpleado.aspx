<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="editarEmpleado.aspx.cs" Inherits="AppRestoSoft.Vista.editarEmpleado" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Listado Empleados</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.4/font/bootstrap-icons.css">
    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.6/css/dataTables.bootstrap5.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.min.css">
    <link href="css/styles.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server" class="container py-4">
        <h3>Empleados</h3>

        <table id="tblEmpleado" class="table table-striped table-hover">
            <thead>
                <tr>
                    <th>idEmpleado</th>
                    <th>Foto</th>
                    <th>Nombre</th>
                    <th>Apellido</th>
                    <th>Documento</th>
                    <th>Teléfono</th>
                    <th>Email</th>
                    <th>Estado</th>
                    <th>Función</th>
                </tr>
            </thead>

            <tbody>
                <asp:Repeater ID="rptEmpleado" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("idEmpleado") %></td>

                            <td>
                                <img class="img-small-menu"
                                    src='<%# string.IsNullOrEmpty(Convert.ToString(Eval("foto")))
                                        ? ResolveUrl("~/img/default.png")
                                        : ResolveUrl("~/" + Convert.ToString(Eval("foto")).TrimStart('~','/')) %>'
                                    alt="foto" />
                            </td>

                            <td><%# Eval("nombre") %></td>
                            <td><%# Eval("apellido") %></td>
                            <td><%# Eval("documento") %></td>
                            <td><%# Eval("telefono") %></td>
                            <td><%# Eval("email") %></td>
                            <td><%# Eval("estado") %></td>

                            <td>
                                <!-- Editar -->
                                <button type="button" class="btn btn-warning action-btn-menu me-1"
                                    data-id='<%# Eval("idEmpleado") %>'
                                    data-nombre='<%# Eval("nombre") %>'
                                    data-apellido='<%# Eval("apellido") %>'
                                    data-documento='<%# Eval("documento") %>'
                                    data-telefono='<%# Eval("telefono") %>'
                                    data-email='<%# Eval("email") %>'
                                    data-estado='<%# Eval("estado") %>'
                                    data-foto='<%# Eval("foto") %>'
                                    onclick="abrirModalEditarEmpleado(this)">
                                    <i class="bi bi-pencil"></i>
                                    <span class="visually-hidden">Editar</span>
                                </button>

                                <!-- Eliminar -->
                                <button type="button" class="btn btn-danger action-btn-menu me-1"
                                    data-id='<%# Eval("idEmpleado") %>'
                                    data-nombre='<%# Eval("nombre") %>'
                                    data-apellido='<%# Eval("apellido") %>'
                                    data-foto='<%# Eval("foto") %>'
                                    onclick="cargarIdEliminarEmpleado(this)">
                                    <i class="bi bi-trash"></i>
                                    <span class="visually-hidden">Eliminar</span>
                                </button>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>


        <div class="modal fade" id="modalEditarEmpleado" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">Editar Empleado</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                    </div>

                    <div class="modal-body">
                        <h7>Referencia</h7>
                        <asp:TextBox ID="txtIdEmpleado" runat="server" CssClass="form-control mb-2" ReadOnly="true" />

                        <h7>Nombre</h7>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control mb-2" />

                        <h7>Apellido</h7>
                        <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control mb-2" />

                        <h7>Documento</h7>
                        <asp:TextBox ID="txtDocumento" runat="server" CssClass="form-control mb-2" />

                        <h7>Teléfono</h7>
                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control mb-2" />

                        <h7>Email</h7>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control mb-2" />

                        <h7>Estado</h7>
                        <asp:TextBox ID="txtEstado" runat="server" CssClass="form-control mb-2" />

                        <div style="text-align: center">
                            <h6 style="padding-bottom: 2px">Foto Actual</h6>
                        </div>

                        <asp:Image ID="imgPreview" runat="server" CssClass="img-thumbnail mt-2"
                            Style="width: 120px; height: 120px; display: block; max-width: 120px; margin: 0 auto 10px auto; object-fit: cover; object-position: 50% 30%;"
                            ImageUrl="~/img/default.png" />

                        <h7>Subir nueva foto</h7>
                        <asp:FileUpload ID="fuFoto" runat="server" CssClass="form-control mt-3" />

                        <asp:HiddenField ID="hfIdEmpleado" runat="server" />
                        <asp:HiddenField ID="hfFoto" runat="server" />
                    </div>

                    <div class="modal-footer">
                        <asp:Button ID="btnEditarEmpleado" runat="server"
                            Text="Guardar Cambios"
                            CssClass="btn btn-primary"
                            OnClick="btnEditarEmpleado_Click"
                            UseSubmitBehavior="true" />
                    </div>

                </div>
            </div>
        </div>


        <div class="modal fade" id="modalEliminarEmpleado" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">Eliminar Empleado</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                    </div>

                    <div class="modal-body" style="text-align: center;">
                        <asp:HiddenField ID="hdIdEliminarE" runat="server" />

                        <h4>¿Desea eliminar este empleado?</h4>

                        <h7>Nombre</h7>
                        <asp:TextBox ID="txtNombreEliminar" runat="server"
                            CssClass="form-control mb-2"
                            ReadOnly="true"
                            BorderStyle="none"
                            Style="font-family: Cooper; font-size: medium; text-align: center" />

                        <asp:Image ID="imgEliminar" runat="server" CssClass="img-thumbnail mt-2"
                            Style="width: 120px; height: 120px; display: block; max-width: 120px; margin: 0 auto 10px auto; object-fit: cover; object-position: 50% 30%;"
                            ImageUrl="~/img/default.png" />

                        <h6 style="color: grey; font-size: smaller">Este cambio será definitivo e irreversible. Si desea continuar pulse "Confirmar".
                        </h6>

                        <asp:Button ID="btnEliminar" runat="server"
                            Text="Confirmar"
                            CssClass="btn btn-danger"
                            OnClick="btnEliminar_Click"
                            UseSubmitBehavior="true" />
                    </div>

                </div>
            </div>
        </div>


        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
        <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.6/js/jquery.dataTables.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.6/js/dataTables.bootstrap5.min.js"></script>

        <script type="text/javascript">
            var txtIdEmpleadoId = '<%= txtIdEmpleado.ClientID %>';
            var txtNombreId = '<%= txtNombre.ClientID %>';
            var txtApellidoId = '<%= txtApellido.ClientID %>';
            var txtDocumentoId = '<%= txtDocumento.ClientID %>';
            var txtTelefonoId = '<%= txtTelefono.ClientID %>';
            var txtEmailId = '<%= txtEmail.ClientID %>';
            var txtEstadoId = '<%= txtEstado.ClientID %>';

            var imgPreviewId = '<%= imgPreview.ClientID %>';
            var hfIdEmpleadoId = '<%= hfIdEmpleado.ClientID %>';
            var hfFotoId = '<%= hfFoto.ClientID %>';

            var hdIdEliminarEId = '<%= hdIdEliminarE.ClientID %>';
            var txtNombreEliminarId = '<%= txtNombreEliminar.ClientID %>';
            var imgEliminarId = '<%= imgEliminar.ClientID %>';
        </script>

        <script type="text/javascript">
            $(document).ready(function () {
                $('#tblEmpleado').DataTable();
            });

            function normalizarUrlFoto(foto) {

                if (!foto) return '<%= ResolveUrl("~/img/default.png") %>';


                foto = foto.replaceAll('\\', '/');


                if (!foto.startsWith('/') && !foto.startsWith('http')) foto = '/' + foto;

                return foto;
            }

            function abrirModalEditarEmpleado(btn) {
                document.getElementById(hfIdEmpleadoId).value = btn.dataset.id || '';
                document.getElementById(txtIdEmpleadoId).value = btn.dataset.id || '';
                document.getElementById(txtNombreId).value = btn.dataset.nombre || '';
                document.getElementById(txtApellidoId).value = btn.dataset.apellido || '';
                document.getElementById(txtDocumentoId).value = btn.dataset.documento || '';
                document.getElementById(txtTelefonoId).value = btn.dataset.telefono || '';
                document.getElementById(txtEmailId).value = btn.dataset.email || '';
                document.getElementById(txtEstadoId).value = btn.dataset.estado || '';

                var foto = normalizarUrlFoto(btn.dataset.foto);
                document.getElementById(imgPreviewId).src = foto;


                document.getElementById(hfFotoId).value = foto.replace(/^\/+/, '');

                var modal = new bootstrap.Modal(document.getElementById('modalEditarEmpleado'));
                modal.show();
            }

            function cargarIdEliminarEmpleado(btn) {
                document.getElementById(hdIdEliminarEId).value = btn.dataset.id || '';

                var nombreCompleto = ((btn.dataset.nombre || '') + ' ' + (btn.dataset.apellido || '')).trim();
                document.getElementById(txtNombreEliminarId).value = nombreCompleto;

                var foto = normalizarUrlFoto(btn.dataset.foto);
                document.getElementById(imgEliminarId).src = foto;

                var modal = new bootstrap.Modal(document.getElementById('modalEliminarEmpleado'));
                modal.show();
            }
        </script>

    </form>
</body>
</html>
