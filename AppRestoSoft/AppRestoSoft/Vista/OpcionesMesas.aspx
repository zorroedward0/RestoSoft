<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/PedidoMesa.Master" AutoEventWireup="true" CodeBehind="OpcionesMesas.aspx.cs" Inherits="AppRestoSoft.Vista.OpcionesMesas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="mesa-card shadow-lg rounded-4 p-4 mb-4">
        <h3 class="mesa-titulo text-center fw-bold mb-4">Pedido de la Mesa</h3>

        <asp:Repeater ID="rptPlatos" runat="server">
            <HeaderTemplate>
                <div class="table-responsive">
                    <table class="table table-dark table-hover table-striped rounded-3 overflow-hidden">
                        <thead class="table-gradient">
                            <tr>
                                <th>Plato</th>
                                <th>Cant.</th>
                                <th>Precio</th>
                                <th>Subtotal</th>
                            </tr>
                        </thead>
                        <tbody>
            </HeaderTemplate>

            <ItemTemplate>
                <tr>
                    <td><%# Eval("nombrePlato") %></td>
                    <td><%# Eval("cantidad") %></td>
                    <td>$ <%# Eval("precio") %></td>
                    <td>$ <%# Eval("subtotal") %></td>
                </tr>
            </ItemTemplate>

            <FooterTemplate>
                </tbody>
                    </table>
                </div>
            </FooterTemplate>
        </asp:Repeater>

        <div class="info-estado mt-3 text-center">
            <asp:Label ID="lblEstadoMesa" CssClass="badge bg-primary estado-pill" runat="server" />
            <asp:Label ID="lblEstadoPedido" CssClass="badge bg-warning text-dark estado-pill" runat="server" />
        </div>
    </div>


    <div class="mesa-card shadow-lg rounded-4 p-4 mt-3 mb-4">
        <h3 class="text-center fw-bold text-light mb-4">Opciones de la Mesa</h3>

        <div class="d-flex flex-wrap justify-content-center gap-3">

            <asp:Button ID="btnPago" runat="server" Text="Continuar Pago"
                CssClass="btn mesa-btn btn-success" OnClick="btnPago_Click" />

            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar Pedido (En Proceso)"
                CssClass="btn mesa-btn btn-danger" OnClick="btnCancelar_Click" />

        </div>

    </div>

    <asp:HiddenField ID="hfNumeroMesa" runat="server" />
    <asp:HiddenField ID="hfTotalPago" runat="server" />
</asp:Content>
