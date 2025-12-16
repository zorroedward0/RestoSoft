<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListaReservas.aspx.cs" Inherits="AppRestoSoft.Vista.ListaReservas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Reservas</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.4/font/bootstrap-icons.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.6/css/dataTables.bootstrap5.min.css" rel="stylesheet" />
    <link href="css\stylesMenuPlatos.css" rel="stylesheet" />
</head>
<body  style="background-color:#FFF8E1">
    <form id="form1" runat="server" class="container py-4">
         <nav class="navbar navbar-expand-lg px-3" style="background-color:#FFF8E1">
     <div class="nav-boton-contenedor">
         <asp:LinkButton ID="lkVolver" runat="server" CssClass="btn-dorado" OnClick="lkVolver_Click">
     <i class="bi bi-arrow-left"></i>
         </asp:LinkButton>
     </div>
 </nav>
        <h3>Reservas</h3>



   
        <table id="tblReservas" class="table table-striped table-hover">
            <thead>
                <tr>
                    <th>#</th>
                    <th>Fecha</th>
                    <th>Hora</th>
                    <th>Cliente</th>
                    <th>Mesa</th>
                    <th>Estado</th>
                    <th>Acción</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptReservas" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("idReserva") %></td>
                            <td><%# Eval("fecha", "{0:yyyy-MM-dd}") %></td>
                            <td><%# Eval("hora") %></td>
                            <td><%# Eval("nombreC") %></td>
                            <td><%# Eval("numeroM") %></td>
                            <td><%# Eval("estadoA") %></td>
                            <td>
                                <button type="button" class="btn btn-warning me-1"
                                    data-id='<%# Eval("idReserva") %>'
                                    data-fecha='<%# Eval("fecha", "{0:yyyy-MM-dd}") %>'
                                    data-hora='<%# Eval("hora") %>'
                                    data-idcliente='<%# Eval("idCliente") %>'
                                    data-idmesa='<%# Eval("idMesa") %>'
                                    data-estado='<%# Eval("estado") %>'
                                    onclick="abrirModalEditar(this)">
                                    <i class="bi bi-pencil"></i>
                                </button>

                                <button type="button" class="btn btn-danger"
                                    data-id='<%# Eval("idReserva") %>'
                                    onclick="abrirModalEliminar(this)">
                                    <i class="bi bi-trash"></i>
                                </button>
                                <asp:Button ID="btnCambiarE" type="button" runat="server" class="btn btn-gold" CommandArgument='<%# Eval("idReserva") %>' OnClick="btnCambiarE_Click" Text="Estado Reserva" />
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>

       
        <div class="modal fade" id="modalReserva" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">Reserva</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body">
                        <asp:HiddenField ID="hfIdReserva" runat="server" />

                        <label>Fecha</label>
                        <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control mb-2" TextMode="Date" />

                        <label>Hora</label>
                        <asp:TextBox ID="txtHora" runat="server" CssClass="form-control mb-2 " TextMode="Time" />

                        <label>Cliente</label>
                        <asp:DropDownList ID="ddlCliente" runat="server" CssClass="form-select mb-2"></asp:DropDownList>

                        <label>Mesa</label>
                        <asp:DropDownList ID="ddlMesa" runat="server" CssClass="form-select mb-2"></asp:DropDownList>
                        <label>Estado</label>
                        <asp:DropDownList ID="ddlEstadoC" runat="server" CssClass="form-select mb-2">
                            <asp:ListItem Value="true">Activa</asp:ListItem>
                            <asp:ListItem Value="false">Inactiva</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="modal-footer">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                    </div>

                </div>
            </div>
        </div>

        <div class="modal fade" id="modalEliminar" tabindex="-1">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">Eliminar Reserva</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body text-center">
                        <asp:HiddenField ID="hfEliminar" runat="server" />
                        <p>¿Desea eliminar esta reserva?</p>
                        <asp:Button ID="btnEliminar" runat="server" Text="Confirmar" CssClass="btn btn-danger" OnClick="btnEliminar_Click" />
                    </div>
                </div>
            </div>
        </div>
        <asp:HiddenField ID="hfEstado" runat="server" />

        <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.6/js/jquery.dataTables.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.6/js/dataTables.bootstrap5.min.js"></script>

        <script>
            $(document).ready(function () {
                $('#tblReservas').DataTable();
            });



            function abrirModalEditar(btn) {
                document.getElementById('<%= hfIdReserva.ClientID %>').value = btn.getAttribute('data-id');
                document.getElementById('<%= txtFecha.ClientID %>').value = btn.getAttribute('data-fecha');
                document.getElementById('<%= txtHora.ClientID %>').value = btn.getAttribute('data-hora');
                document.getElementById('<%= ddlCliente.ClientID %>').value = btn.getAttribute('data-idcliente');
                document.getElementById('<%= ddlMesa.ClientID %>').value = btn.getAttribute('data-idmesa');
                var estado = btn.getAttribute("data-estado");
                document.getElementById('<%= ddlEstadoC.ClientID %>').value = (estado === "True" || estado === "true") ? "true" : "false";

                var modal = new bootstrap.Modal(document.getElementById('modalReserva'));
                modal.show();
            }

            function abrirModalEliminar(btn) {
                document.getElementById('<%= hfEliminar.ClientID %>').value = btn.getAttribute('data-id');
                var modal = new bootstrap.Modal(document.getElementById('modalEliminar'));
                modal.show();
            }

        </script>
        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    </form>
</body>
</html>
