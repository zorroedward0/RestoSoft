<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MenuProveedores.aspx.cs" Inherits="AppRestoSoft.Vista.MenuProveedores" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger fw-bold"></asp:Label>
            <div class="bg-dark text-white">

                <div class="modal-header">
                    <h5 class="modal-title" id="ModalOpcionesLabel">Opciones Disponibles</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body text-center">

                    <h5>Numero Proveedor:</h5>
                    <asp:TextBox ID="txtIdProovedorO" runat="server" CssClass="form-control" Placeholder="Escriba aquí el id del proveedor:" AutoPostBack="true"
                        OnTextChanged="txtBuscar_TextChanged"></asp:TextBox>




                    <button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#modalCrearProveedor">
                        Crear proveedor
                    </button>



                    <asp:Button ID="btnEditar" runat="server"
                        Text="Editar"
                        CssClass="btn btn-warning m-2"
                        OnClick="btnEditar_Click" OnClientClick="$('#modalEditarProveedor').modal('show'); return false;" />

                    <asp:Button ID="btnEliminar" runat="server"
                        Text="Eliminar"
                        CssClass="btn btn-danger m-2"
                        OnClick="btnEliminar_Click" OnClientClick="$('#modalEliminarProveedor').modal('show'); return false; " />
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
                </div>

            </div>
        </div>




        <div class="modal fade" id="modalCrearProveedor" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header bg-success text-white">
                        <h5 class="modal-title">Crear Proveedor</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body">

                        <label>Nombre:</label>
                        <asp:TextBox ID="txtProveedorNombre" runat="server" CssClass="form-control"></asp:TextBox>

                        <label class="mt-2">Teléfono:</label>
                        <asp:TextBox ID="txtProveedorTelefono" runat="server" CssClass="form-control"></asp:TextBox>

                        <label class="mt-2">Email:</label>
                        <asp:TextBox ID="txtProveedorEmail" runat="server" CssClass="form-control"></asp:TextBox>

                    </div>

                    <div class="modal-footer">
                        <asp:Button ID="btnGuardarProveedor" runat="server"
                            Text="Guardar"
                            CssClass="btn btn-success" OnClick="btnGuardarProveedor_Click" />
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    </div>

                </div>
            </div>
        </div>
        <div class="modal fade" id="modalEditarProveedor" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header bg-warning">
                        <h5 class="modal-title">Editar Proveedor</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body">

                        <asp:HiddenField ID="hfIdProveedorEditar" runat="server" />

                        <label>Nombre:</label>
                        <asp:TextBox ID="txtEditarNombre" runat="server" CssClass="form-control"></asp:TextBox>

                        <label class="mt-2">Teléfono:</label>
                        <asp:TextBox ID="txtEditarTelefono" runat="server" CssClass="form-control"></asp:TextBox>

                        <label class="mt-2">Email:</label>
                        <asp:TextBox ID="txtEditarEmail" runat="server" CssClass="form-control"></asp:TextBox>

                    </div>

                    <div class="modal-footer">
                        <asp:Button ID="btnActualizarProveedor" runat="server"
                            Text="Editar"
                            CssClass="btn btn-warning" OnClick="btnActualizarProveedor_Click" />
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    </div>

                </div>
            </div>
        </div>
        <div class="modal fade" id="modalEliminarProveedor" tabindex="-1">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">

                    <div class="modal-header bg-danger text-white">
                        <h5 class="modal-title">Eliminar Proveedor</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body text-center">

                        <asp:HiddenField ID="hfIdProveedorEliminar" runat="server" />

                        <p class="fw-bold" style="font-size: 18px;">
                            ¿Desea eliminar este proveedor permanentemente?
                        </p>

                        <p class="fw-bold text-primary" style="font-size: 20px;">
                            <asp:Label ID="lblNombreProveedorEliminar" runat="server"></asp:Label>
                        </p>

                        <p class="text-danger fw-bold">Esta acción es irreversible.</p>

                    </div>

                    <div class="modal-footer justify-content-center">
                        <asp:Button ID="btnEliminarProveedor" runat="server"
                            Text="Eliminar"
                            CssClass="btn btn-danger px-4" OnClick="btnEliminarProveedor_Click" />
                        <button type="button" class="btn btn-secondary px-4" data-bs-dismiss="modal">
                            Cancelar
                        </button>
                    </div>

                </div>
            </div>
        </div>

        <asp:HiddenField ID="hfIdProovedor" runat="server" />

        <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>

    </form>
</body>
</html>
