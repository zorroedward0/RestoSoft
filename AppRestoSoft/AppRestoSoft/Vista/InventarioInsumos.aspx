<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InventarioInsumos.aspx.cs" Inherits="gestionInventario.Vista.InventarioInsumos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Inventario de Insumos</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="icon" type="image/x-icon" href="Imagenes/MesaFav.png" />
</head>

<body>
    <form id="form1" runat="server" class="container py-4">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <button type="button" class="btn btn-success me-1"
            data-bs-toggle="modal"
            data-bs-target="#modalEntrada"
            onclick="configurarModal(this, 'Entrada')">
            Registrar
        </button>

        <h3>Inventario de Insumos</h3>


        <table id="tblInsumos" class="table table-striped table-hover">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Nombre del Insumo</th>
                    <th>Unidad de Medida</th>
                    <th>Cantidad Actual</th>
                    <th>Estado</th>
                    <th>ID Proveedor</th>
                    <th>Proveedor</th>
                    <th>Función</th>
                </tr>
            </thead>

            <tbody>
                <asp:Repeater ID="rptInsumos" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("idInsumo") %></td>
                            <td><%# Eval("nombre") %></td>
                            <td><%# Eval("unidadMedida") %></td>
                            <td><%# Eval("cantidadActual") %></td>

                            <td><%# (Eval("estado") != DBNull.Value && Convert.ToInt32(Eval("estado")) == 1) ? "Disponible" : "No disponible" %></td>
                            <td><%# Eval("idProovedor") %></td>
                            <td><%# Eval("NombreProveedor") %></td>

                            <td>



                                <button type="button" class="btn btn-danger me-1"
                                    data-bs-toggle="modal"
                                    data-bs-target="#modalSalida"
                                    data-id='<%# Eval("idInsumo") %>'
                                    data-nombre='<%# Eval("nombre") %>'
                                    onclick="configurarModal(this, 'Salida')">
                                    Eliminar
                                </button>


                                <button type="button" class="btn btn-warning"
                                    data-bs-toggle="modal"
                                    data-bs-target="#modalAjuste"
                                    data-id='<%# Eval("idInsumo") %>'
                                    data-nombre='<%# Eval("nombre") %>'
                                    data-medida='<%# Eval("unidadMedida") %>'
                                    data-cantidad='<%# Eval("cantidadActual") %>'
                                    data-estado='<%# Eval("estado") %>'
                                    data-proveedor='<%# Eval("NombreProveedor") %>'
                                    onclick="configurarModal(this, 'Ajuste')">
                                    Editar
                                </button>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>



        <div class="modal fade" id="modalEntrada" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">Registrar Nuevo Insumo</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body">

                        <asp:HiddenField ID="hfIdInsumoEntrada" runat="server" />

                        <label>Nombre del Insumo:</label>
                        <asp:TextBox ID="txtNombreEntrada" runat="server" CssClass="form-control"></asp:TextBox>

                        <label class="mt-2">Unidad de Medida:</label>
                        <asp:TextBox ID="txtUnidadEntrada" runat="server" CssClass="form-control"></asp:TextBox>


                        <label class="mt-2">Cantidad Inicial:</label>
                        <asp:TextBox ID="txtCantidadEntrada" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        <label class="mt-2">Seleccione Proveedor:</label>
                        <asp:DropDownList ID="ddlProveedorEntrada" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Seleccione un proveedor" Value="" />
                        </asp:DropDownList>

                        <label class="mt-2">Seleccione Estado:</label>
                        <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select mb-2">
                            <asp:ListItem Value="true">Disponible</asp:ListItem>
                            <asp:ListItem Value="false">No Disponible</asp:ListItem>
                        </asp:DropDownList>


                    </div>

                    <div class="modal-footer">
                        <asp:Button ID="btnConfirmarEntrada" runat="server"
                            Text="Registrar"
                            CssClass="btn btn-success"
                            OnClick="btnConfirmarEntrada_Click" />
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    </div>

                </div>
            </div>
        </div>



        <div class="modal fade" id="modalSalida" tabindex="-1">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content p-3">

                    <div class="modal-header">
                        <h4 class="modal-title">Eliminar Insumo</h4>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body text-center">

                        <h5 class="fw-bold">¿Desea eliminar este insumo del inventario?</h5>

                        <p class="mt-3 mb-0 fw-bold">Nombre del Insumo</p>
                        <p id="lblNombreEliminar" class="text-danger fw-bold" style="font-size: 18px;"></p>

                        <asp:HiddenField ID="hfIdInsumoSalida" runat="server" />

                        <p class="mt-4 text-muted">
                            Esta acción es <strong>definitiva e irreversible</strong>.<br />
                            Si desea continuar pulse “Confirmar”.
                        </p>

                    </div>

                    <div class="modal-footer justify-content-center">
                        <asp:Button ID="btnConfirmarSalida" runat="server"
                            Text="Confirmar"
                            CssClass="btn btn-danger px-4"
                            OnClick="btnConfirmarSalida_Click" />

                        <button type="button" class="btn btn-secondary px-4" data-bs-dismiss="modal">
                            Cancelar
                        </button>
                    </div>

                </div>
            </div>
        </div>




        <div class="modal fade" id="modalAjuste" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header bg-warning">
                        <h5 class="modal-title">Editar Insumo</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body">

                        <asp:HiddenField ID="hfIdInsumoAjuste" runat="server" />

                        <label>Nombre del Insumo:</label>
                        <asp:TextBox ID="txtNombreAjuste" runat="server" CssClass="form-control"></asp:TextBox>

                        <label class="mt-2">Unidad de Medida:</label>
                        <asp:TextBox ID="txtUnidadAjuste" runat="server" CssClass="form-control"></asp:TextBox>

                        <label class="mt-2">Stock Actual:</label>
                        <asp:TextBox ID="txtNuevoStock" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>

                        <label class="mt-2">Seleccione Estado:</label>
                        <asp:DropDownList ID="txtEstadoAjuste" runat="server" CssClass="form-select mb-2">
                            <asp:ListItem Value="true">Disponible</asp:ListItem>
                            <asp:ListItem Value="false">No Disponible</asp:ListItem>
                        </asp:DropDownList>

                        <label class="mt-2">Seleccionar Proveedor:</label>
                        <asp:DropDownList ID="ddlInsumoEditar" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Seleccione un proveedor" Value="" />
                        </asp:DropDownList>

                    </div>

                    <div class="modal-footer">
                        <asp:Button ID="btnConfirmarAjuste" runat="server"
                            Text="Guardar Cambios"
                            CssClass="btn btn-warning"
                            OnClick="btnConfirmarAjuste_Click" />
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    </div>

                </div>
            </div>
        </div>
        <a href="MenuProveedores.aspx" class="btn btn-primary">
            Abrir Opciones
        </a>










        <script type="text/javascript">
            function configurarModal(btn, tipo) {

                var id = $(btn).data('id');
                var nombre = $(btn).data('nombre');
                var medida = $(btn).data('medida');
                var cantidad = $(btn).data('cantidad');
                var proveedor = $(btn).data('proveedor');

                if (tipo === 'Entrada') {

                    $("#<%=hfIdInsumoEntrada.ClientID%>").val(id);
                    $("#<%=txtNombreEntrada.ClientID%>").val("");
                    $("#<%=txtUnidadEntrada.ClientID%>").val("");
                    $("#<%=txtCantidadEntrada.ClientID%>").val("");
                    $("#<%=ddlProveedorEntrada.ClientID%>").val("");

                }

                if (tipo === "Salida") {

                    $("#<%=hfIdInsumoSalida.ClientID%>").val(id);
                    $("#lblInsumoSalida").text(nombre);

                }

                if (tipo === "Ajuste") {

                    $("#<%=hfIdInsumoAjuste.ClientID%>").val(id);
                    $("#<%=txtNombreAjuste.ClientID%>").val(nombre);
                    $("#<%=txtUnidadAjuste.ClientID%>").val(medida);
                    $("#<%=txtNuevoStock.ClientID%>").val(cantidad);
                    $("#<%=ddlInsumoEditar.ClientID%>").val(proveedor);

                }

            }

        </script>
        <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    </form>
</body>
</html>
