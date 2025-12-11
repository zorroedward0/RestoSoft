<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/PedidoMesa.Master" AutoEventWireup="true" CodeBehind="TipoPagos.aspx.cs" Inherits="AppRestoSoft.Vista.TipoPagos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script src="https://checkout.epayco.co/checkout.js"></script>

    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">

                <div class="card shadow-lg border-0 rounded-4">
                    <div class="card-body p-4 text-center">

                        <h3 class="fw-bold mb-3">
                            <i class="bi bi-credit-card"></i>Pago con ePayco
                        </h3>

                        <p class="text-muted mb-4">
                            Confirma el valor y procede con el pago seguro.
                        </p>

                        <div class="mb-3">
                            <label class="form-label fw-semibold">Total a pagar</label>
                            <div class="display-5 fw-bold text-success" id="labelTotal" runat="server">
                            </div>
                        </div>

                        <input type="hidden" id="IdCliente" runat="server" clientidmode="Static" />
                        <input type="hidden" id="Total" runat="server" clientidmode="Static" />

                        <button type="button" id="btnRealizarPago" class="btn btn-success w-100 py-2 rounded-3">
                            <i class="bi bi-cash-coin"></i>Realizar Pago
                        </button>

                    </div>
                </div>

            </div>
        </div>
    </div>
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">

                <div class="card shadow-lg border-0 rounded-4">
                    <div class="card-body p-4 text-center">

                        <h3 class="fw-bold mb-3">
                            <i class="bi bi-cash"></i>Pago en Efectivo
                        </h3>

                        <p class="text-muted mb-4">
                            Cancela directamente en el punto de pago y genera la factura.
                        </p>


                        <div class="mb-3">
                            <label class="form-label fw-semibold">Total a pagar</label>
                            <div class="display-5 fw-bold text-success" id="LabelTotal2" runat="server">
                            </div>
                        </div>

                        <asp:HiddenField ID="hfTotalEfectivo" runat="server" ClientIDMode="Static" />
                        <asp:HiddenField ID="hfPedidoEfectivo" runat="server" ClientIDMode="Static" />

                        <asp:Button
                            ID="btnGenerarFactura"
                            runat="server"
                            Text="Generar Factura"
                            CssClass="btn btn-primary w-100 py-2 rounded-3 fw-bold"
                            OnClick="btnGenerarFactura_Click" />

                    </div>
                </div>

            </div>
        </div>
    </div>


    <script>
        document.getElementById("btnRealizarPago").addEventListener("click", function () {
            var numeroMesa = document.getElementById("hfNumeroMesa").value;
            var handler = ePayco.checkout.configure({
                key: "f82f0321a1d96bf56df437eff5cd1651",
                test: true
            });

            handler.open({
                name: "Mi carrito",
                description: "Compra de productos",
                invoice: document.getElementById("IdCliente").value,
                currency: "cop",
                amount: document.getElementById("Total").value,
                tax_base: "0",
                tax: "0",
                country: "co",
                lang: "es",
                external: "false",
                response: "https://marcy-aerogenic-shanika.ngrok-free.dev/Vista/ConfirmacionPago.aspx",
                confirmation: "https://marcy-aerogenic-shanika.ngrok-free.dev/Vista/ConfirmacionPago.aspx",
                extra1: document.getElementById("hfNumeroMesa").value,
                methodsDisable: ["SP"]
            });
        });
    </script>
    <asp:HiddenField ID="hfNumeroMesa" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hdnValorTotal" runat="server" />
    <asp:HiddenField ID="hfIdPedido" runat="server" />
</asp:Content>
