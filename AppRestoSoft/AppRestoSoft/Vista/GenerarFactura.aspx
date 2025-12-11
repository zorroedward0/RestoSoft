<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GenerarFactura.aspx.cs" Inherits="AppRestoSoft.Vista.GenerarFactura" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="ticket-container printable">

                <div class="ticket-title">FACTURA</div>

                <div class="ticket-section">
                    <div>
                        <strong>Pedido:</strong>
                        <asp:Label ID="lblIdPedido" runat="server" />
                    </div>
                    <div>
                        <strong>Fecha:</strong>
                        <asp:Label ID="lblFecha" runat="server" />
                    </div>
                    <div>
                        <strong>Método:</strong>
                        <asp:Label ID="lblMetodoPago" runat="server" />
                    </div>
                    <div>
                        <strong>Estado:</strong>
                        <asp:Label ID="lblEstado" runat="server" />
                    </div>
                    <div>
                        <strong>SubTotal:</strong>
                        <asp:Label ID="lblSubTotal" runat="server" />
                    </div>
                    <div>
                        <strong>Iva:</strong>
                        <asp:Label ID="lblIva" runat="server" />
                    </div>
                    <div>
                        <strong>Total:</strong>
                        <asp:Label ID="lblTotal" runat="server" />
                    </div>
                </div>

                <div class="ticket-line"></div>

                <asp:Repeater ID="rptPlatos" runat="server">
                    <ItemTemplate>
                        <div class="ticket-row">
                            <span><%# Eval("nombrePlato") %></span>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <button id="btnImprimir" onclick="window.print()">Imprimir</button>
                <asp:Button ID="btnVolver" runat="server" Text="Volver"  OnClick="btnVolver_Click"/>

            </div>
        </div>
    </form>
</body>
</html>
