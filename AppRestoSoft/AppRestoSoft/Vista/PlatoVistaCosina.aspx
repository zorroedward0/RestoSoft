<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlatoVistaCosina.aspx.cs" Inherits="AppRestoSoft.Vista.PlatoVistaCosina" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Pedidos Cocina</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>

    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>


        <div class="container mt-4">

            <h2 class="text-center mb-4">Pedidos en Cocina</h2>

            <asp:Repeater ID="rpPedidos" runat="server" OnItemCommand="rpPedidos_ItemCommand">
                <HeaderTemplate>
                    <table class="table table-bordered table-hover">
                        <thead class="table-dark">
                            <tr>
                                <th>ID Pedido</th>
                                <th>Observaciones</th>
                                <th>Estado</th>
                                <th>Acciones</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>

                <ItemTemplate>
                    <tr>
                        <td><%# Eval("idPedido") %></td>
                        <td><%# Eval("observaciones") %></td>
                        <td><%# Eval("estado") %></td>
                        <td>
                            <asp:Button
                                runat="server"
                                CssClass="btn btn-primary btn-sm"
                                Text="Ver Detalles"
                                CommandName="Detalles"
                                CommandArgument='<%# Eval("idPedido") %>' />

                            <asp:Button
                                runat="server"
                                CssClass="btn btn-warning btn-sm"
                                Text="PREPARANDO"
                                CommandName="Preparar"
                                CommandArgument='<%# Eval("idPedido") %>' />
                            <asp:Button
                                runat="server"
                                CssClass="btn btn-success btn-sm"
                                Text="PLATO LISTO"
                                CommandName="Recoger"
                                CommandArgument='<%# Eval("idPedido") %>' />

                        </td>
                    </tr>
                </ItemTemplate>

                <FooterTemplate>
                    </tbody>
                </table>
                </FooterTemplate>
            </asp:Repeater>

        </div>
        <!-- MODAL -->
        <div class="modal fade" id="modalDetalles" clientidmode="Static">

            <div class="modal-dialog modal-lg">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">Detalles del Pedido</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body">
                        <asp:Repeater ID="rpDetalles" runat="server">
                            <HeaderTemplate>
                                <table class="table table-striped">
                                    <thead class="table-dark">
                                        <tr>
                                            <th>Plato</th>
                                            <th>Cantidad</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("nombrePlato") %></td>
                                    <td><%# Eval("cantidad") %></td>
                                </tr>
                            </ItemTemplate>

                            <FooterTemplate>
                                </tbody>
                        </table>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>

                </div>
            </div>
        </div>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>

        <script>
            function abrirModalDetalles() {
                var modal = new bootstrap.Modal(document.getElementById('modalDetalles'));
                modal.show();
            }
        </script>
    </form>
</body>
</html>

