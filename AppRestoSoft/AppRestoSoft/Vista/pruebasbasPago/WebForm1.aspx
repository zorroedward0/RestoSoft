<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PedidoNuevo.aspx.cs" Inherits="AppRestoSoft.Vista.PedidoNuevo" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Nuevo Pedido</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="p-4">

    <form id="form1" runat="server" class="container">

        <h2 class="mb-4">Crear Pedido</h2>
        <div class="mb-3">
            <label>Mesa:</label>
            <asp:DropDownList ID="ddlMesa" runat="server" CssClass="form-select"></asp:DropDownList>
        </div>
        <div class="mb-3">
            <label>Plato:</label>
            <asp:DropDownList ID="ddlPlato" runat="server" CssClass="form-select"></asp:DropDownList>
        </div>
        <div class="mb-3">
            <label>Cantidad:</label>
            <asp:TextBox ID="txtCantidad" runat="server" TextMode="Number" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="mb-3">
            <label>Observaciones:</label>
            <asp:TextBox ID="txtObs" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="mb-3">
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar Plato" CssClass="btn btn-primary" OnClick="btnAgregar_Click" />
            <asp:Button ID="btnFinalizar" runat="server" Text="Enviar a Cocina" CssClass="btn btn-success ms-3" OnClick="btnFinalizar_Click" />
        </div>
        <asp:GridView ID="gvDetalle" runat="server" CssClass="table table-bordered" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField DataField="idPlato" HeaderText="ID Plato" />
                <asp:BoundField DataField="nombrePlato" HeaderText="Plato" />
                <asp:BoundField DataField="cantidad" HeaderText="Cantidad" />
            </Columns>
        </asp:GridView>

    </form>

</body>
</html>
