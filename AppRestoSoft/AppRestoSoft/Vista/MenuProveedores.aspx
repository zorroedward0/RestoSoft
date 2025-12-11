<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MenuProveedores.aspx.cs" Inherits="AppRestoSoft.Vista.MenuProveedores" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    
    <link rel="icon" type="image/x-icon" href="Imagenes/iconProovedor.png" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        .panel {
            width: 420px;
            min-height: 380px;
        }

        .lista {
            width: 420px;
            min-height: 380px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="container d-flex justify-content-center align-items-start gap-4 mt-4">

            <div class="panel bg-dark text-white p-4 rounded-4 shadow-lg">

                <h4 class="text-center mb-3 fw-bold">Opciones Disponibles</h4>

                <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger fw-bold text-center d-block mb-2"></asp:Label>

                <label class="fw-bold">Escriba el Número del Proveedor:</label>

                <asp:TextBox ID="txtIdProovedorO" runat="server"
                    CssClass="form-control mb-3"
                    Placeholder="Escriba aquí el id del proveedor:"
                    AutoPostBack="true"
                    OnTextChanged="txtBuscar_TextChanged"></asp:TextBox>

                <div class="d-flex flex-column">

                    <button type="button"
                        class="btn btn-primary btn-sm px-3 py-2 mb-2"
                        data-bs-toggle="modal" data-bs-target="#modalCrearProveedor">
                        Crear proveedor
                    </button>

                    <asp:Button ID="btnEditar" runat="server"
                        Text="Editar"
                        CssClass="btn btn-warning btn-sm px-3 py-2 mb-2"
                        OnClick="btnEditar_Click"
                        OnClientClick="$('#modalEditarProveedor').modal('show'); return false;" />

                    <asp:Button ID="btnEliminar" runat="server"
                        Text="Eliminar"
                        CssClass="btn btn-danger btn-sm px-3 py-2"
                        OnClick="btnEliminar_Click"
                        OnClientClick="$('#modalEliminarProveedor').modal('show'); return false;" />

                </div>

            </div>


            <div class="lista bg-dark text-white p-4 rounded-4 shadow-lg">

                <h4 class="text-center fw-bold mb-3">Datos Proveedores</h4>

                <div class="table-responsive rounded-4">
                    <table id="tblInsumos" class="table table-dark table-hover text-center rounded-4 overflow-hidden mb-0">
                        <thead class="table-secondary text-dark">
                            <tr>
                                <th>Id Del Proveedor</th>
                                <th>Nombre Del Proveedor</th>
                            </tr>
                        </thead>

                        <tbody>
                            <asp:Repeater ID="rptProveedores" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("idProovedor") %></td>
                                        <td><%# Eval("nombre") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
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
                            CssClass="btn btn-danger px-4"
                            OnClick="btnEliminarProveedor_Click" />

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
        <script src="jsinventario\Inventario.js"></script>
        <script src="jsinventario\JsProveedor.js"></script>
    </form>
</body>
</html>