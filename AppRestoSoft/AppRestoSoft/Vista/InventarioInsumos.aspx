<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InventarioInsumos.aspx.cs" Inherits="gestionInventario.Vista.InventarioInsumos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Inventario de Insumos</title>
    
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="icon" type="image/x-icon" href="Imagenes/MesaFav.png" />
</head>
<body>
    <form id="form1" runat="server" class="container py-4">
        <h3>Inventario de Insumos</h3>

        <table id="tblInsumos" class="table table-striped table-hover">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Nombre</th>
                    <th>Stock</th>
                    <th>Proveedor</th>
                    <th>Función</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptInsumos" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("IdInsumo") %></td>
                            <td><%# Eval("Nombre") %></td>
                            <td><%# Eval("Stock") %></td>
                            <td><%# Eval("nombreProovedor") %></td>

                            <td>
                                <button type="button" 
                                    class="btn btn-success me-1"
                                    data-bs-toggle="modal"
                                    data-bs-target="#modalEntrada"
                                    data-id='<%# Eval("IdInsumo") %>'
                                    data-nombre='<%# Eval("Nombre") %>'         data-proveedor='<%# Eval("nombreProovedor") %>' onclick="configurarModal(this, 'Entrada')">
                                    Entrada
                                </button>

                                <button type="button" 
                                    class="btn btn-danger me-1"
                                    data-bs-toggle="modal"
                                    data-bs-target="#modalSalida"
                                    data-id='<%# Eval("IdInsumo") %>'
                                    data-nombre='<%# Eval("Nombre") %>'         data-proveedor='<%# Eval("nombreProovedor") %>' onclick="configurarModal(this, 'Salida')">
                                    Salida
                                </button>

                                <button type="button" 
                                    class="btn btn-warning"
                                    data-bs-toggle="modal"
                                    data-bs-target="#modalAjuste"
                                    data-id='<%# Eval("IdInsumo") %>'
                                    data-nombre='<%# Eval("Nombre") %>'         data-proveedor='<%# Eval("nombreProovedor") %>' onclick="configurarModal(this, 'Ajuste')">
                                    Ajuste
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
                <h5 class="modal-title">Entrada de Insumo para: <span id="lblInsumoEntrada" class="fw-bold"></span></h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>
            <div class="modal-body">
                <asp:HiddenField ID="hfIdInsumoEntrada" runat="server" /> 
                
                <div class="mb-3">
                    <label for="<%= txtProveedorEntrada.ClientID %>">Proveedor:</label>
                    <asp:TextBox ID="txtProveedorEntrada" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <label>Cantidad a ingresar:</label>
                <asp:TextBox ID="txtCantidadEntrada" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
            </div>
            <div class="modal-footer">
                <asp:Button ID="btnConfirmarEntrada" runat="server" Text="Confirmar" CssClass="btn btn-success" OnClick="btnConfirmarEntrada_Click"/>
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
            </div>
        </div>
    </div>
</div>


        <div class="modal fade" id="modalSalida" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">
                            Salida de Insumo: <span id="lblInsumoSalida" class="fw-bold"></span> 
                            <small class="text-muted" id="lblProveedorSalida"></small>
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <asp:HiddenField ID="hfIdInsumoSalida" runat="server" /> 
                        <label>Cantidad a retirar:</label>
                        <asp:TextBox ID="txtCantidadSalida" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="btnConfirmarSalida" runat="server" Text="Confirmar" CssClass="btn btn-danger" OnClick="btnConfirmarSalida_Click"/>
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    </div>
                </div>
            </div>
        </div>


        <div class="modal fade" id="modalAjuste" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">
                            Ajustar Stock de: <span id="lblInsumoAjuste" class="fw-bold"></span> 
                            <small class="text-muted" id="lblProveedorAjuste"></small>
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <asp:HiddenField ID="hfIdInsumoAjuste" runat="server" /> 
                        <label>Nuevo Stock:</label>
                        <asp:TextBox ID="txtNuevoStock" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="btnConfirmarAjuste" runat="server" Text="Confirmar" CssClass="btn btn-warning" OnClick="btnConfirmarAjuste_Click"/>
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    </div>
                </div>
            </div>
        </div>

        <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>

        

<script type="text/javascript">
    function configurarModal(btn, tipo) {
        var idInsumo = $(btn).data('id');
        var nombreInsumo = $(btn).data('nombre');
        var proveedorInsumo = $(btn).data('proveedor'); 

        var hfId = '';
        var txtCantidad = '';
        var lblInsumo = '';
        var txtProveedor = ''; 

        
        if (tipo === 'Entrada') {
            hfId = '#<%= hfIdInsumoEntrada.ClientID %>';
            txtCantidad = '#<%= txtCantidadEntrada.ClientID %>';
            lblInsumo = '#lblInsumoEntrada';
            txtProveedor = '#<%= txtProveedorEntrada.ClientID %>';
        } else if (tipo === 'Salida') {
            hfId = '#<%= hfIdInsumoSalida.ClientID %>';
            txtCantidad = '#<%= txtCantidadSalida.ClientID %>';
            lblInsumo = '#lblInsumoSalida';
        } else if (tipo === 'Ajuste') {
            hfId = '#<%= hfIdInsumoAjuste.ClientID %>';
            txtCantidad = '#<%= txtNuevoStock.ClientID %>';
            lblInsumo = '#lblInsumoAjuste';
        }

        
        $(hfId).val(idInsumo);

        
        $(txtCantidad).val('');

        
        $(lblInsumo).text(nombreInsumo);

        
        if (tipo === 'Entrada') {
            $(txtProveedor).val(proveedorInsumo);
        }
    }
</script>
    </form>
</body>
</html>