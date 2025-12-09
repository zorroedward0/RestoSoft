<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/PedidoMesa.Master" AutoEventWireup="true" CodeBehind="OpcionesMesas.aspx.cs" Inherits="AppRestoSoft.Vista.OpcionesMesas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css" rel="stylesheet" />
    <link href="OpcionesMesas.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="page-wrap container-lg py-4">

        <div class="header d-flex justify-content-between align-items-center mb-4">
            <h2 class="title">Pedido de la Mesa</h2>
            <div>
                <asp:Label ID="lblEstadoMesa" CssClass="badge bg-primary fs-6 me-2" runat="server" />
                <asp:Label ID="lblEstadoPedido" CssClass="badge bg-warning text-dark fs-6" runat="server" />
            </div>
        </div>

        <asp:UpdatePanel runat="server" ID="upPlatos">
            <ContentTemplate>

                <div class="platos-container">
                    <asp:Repeater ID="rptPlatos" runat="server">
                        <ItemTemplate>
                            <div class="plato-item cardFade">
                                <div class="card cardEstilo">

                                    <asp:Image ID="img5" runat="server"
                                        ImageUrl='<%# noImagen(Eval("imagen")) %>'
                                        CssClass="imagenPlato" />

                                    <div class="card-body">

                                        <h5 class="tituloPlato"><%# Eval("nombrePlato") %></h5>

                                        <p class="descripcionPlato">Cantidad: <strong><%# Eval("cantidad") %></strong></p>
                                        <p class="descripcionPlato">Precio: <strong><%# Eval("precio", "{0:C0}") %></strong></p>
                                        <p class="precioPlato">Subtotal: <strong><%# Eval("subtotal", "{0:C0}") %></strong></p>

                                        <asp:Button
                                            ID="btnCambio"
                                            runat="server"
                                            Text="Cambio"
                                            OnClick="btnCambio_Click"
                                            CssClass="btnAgregar"
                                            CommandArgument='<%# Eval("idDetallePedido") + "|" + Eval("idPlato") + "|" + Eval("idPedido") %>' />
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>



        <div class="actions mt-4 d-flex flex-wrap gap-3 justify-content-center">
            <asp:Button ID="btnPago" runat="server" Text="Continuar Pago"
                CssClass="btn mesa-btn btn-success px-4 py-2" OnClick="btnPago_Click" />

            <asp:Button ID="btnCancelar" runat="server"
                Text="Cancelar Pedido (En Proceso)"
                CssClass="btn mesa-btn btn-danger px-4 py-2"
                OnClick="btnCancelar_Click"
                data-bs-toggle="modal" data-bs-target="#modalDevolucion"
                OnClientClick="return false;" />
            <asp:Button ID="btnAgregarP" runat="server" Text="Agregar al Pedido" OnClick="btnAgregarP_Click" CssClass="btnAgregar" />

        </div>


        <div class="modal fade" id="modalDevolucion" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-md modal-dialog-centered">
                <div class="modal-content modalDevolucion">

                    <div class="modal-header modalHeaderDevolucion">
                        <h5 class="modal-title">Procesar Devolución</h5>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body modalBodyDevolucion">

                        <div class="inputGrupo">
                            <label class="labelModal">Fecha de Devolución</label>
                            <input type="date" id="txtFechaDevolucion" runat="server" class="form-control inputModal" />
                        </div>

                        <div class="inputGrupo">
                            <label class="labelModal">Monto a Devolver</label>
                            <input type="number" id="txtMontoDevolucion" runat="server" class="form-control inputModal" readonly />
                        </div>

                        <div class="inputGrupo">
                            <label class="labelModal">Motivo</label>
                            <textarea id="txtMotivoDevolucion" class="form-control textareaModal" rows="3"
                                placeholder="Escribe aquí el motivo de la devolución..." runat="server"></textarea>
                        </div>

                    </div>

                    <div class="modal-footer modalFooterDevolucion">
                        <asp:Button ID="btnConfirmarD" runat="server" Text="Confirmar" OnClick="btnConfirmarD_Click" />
                    </div>

                </div>
            </div>
        </div>

        <asp:HiddenField ID="hfNumeroMesa" runat="server" />
        <asp:HiddenField ID="hfTotalPago" runat="server" />
        <asp:HiddenField ID="hfIdPedido" runat="server" />
    </div>

</asp:Content>
