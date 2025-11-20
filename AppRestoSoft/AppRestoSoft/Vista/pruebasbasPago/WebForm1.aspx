<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="AppRestoSoft.Vista.pruebabasPago.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <div class="container mt-5">
         <h3 class="mb-4">Método de pago</h3>
         <div class="mb-3">
             <label for="ddlMetodo" class="form-label">Método de pago</label>
             <asp:DropDownList ID="ddlMetodo" runat="server" CssClass="form-select">
                 <asp:ListItem Text="Seleccione..." Value="" />
                 <asp:ListItem Text="Efectivo" Value="Efectivo" />
                 <asp:ListItem Text="Tarjeta de crédito" Value="Tarjeta" />
                 <asp:ListItem Text="Transferencia bancaria" Value="Transferencia" />
                 <asp:ListItem Text="Nequi" Value="Nequi" />
             </asp:DropDownList>
         </div>
         <div class="mb-3">
             <label for="txtMonto" class="form-label">Monto</label>
             <asp:TextBox ID="txtMonto" runat="server" CssClass="form-control" placeholder="Ingrese el monto" />
         </div>
         <asp:Button ID="Button1" runat="server" Text="Registrar pago" OnClick="btnPago_Click" />
         <div class="container mt-5">
             <h3 class="mb-4">Registro de pedido</h3>
             <div class="mb-3">
                 <label for="ddlPlato" class="form-label">Plato</label>
                 <asp:DropDownList ID="ddlPlato" runat="server" CssClass="form-select">
                     <asp:ListItem Text="Seleccione..." Value="" />
                     <asp:ListItem Text="Bandeja paisa" Value="Bandeja paisa" />
                     <asp:ListItem Text="Ajiaco" Value="Ajiaco" />
                     <asp:ListItem Text="Tamales" Value="Tamales" />
                 </asp:DropDownList>
             </div>
             <div class="mb-3">
                 <label for="txtCantidad" class="form-label">Cantidad</label>
                 <asp:TextBox ID="txtCantidad" runat="server" CssClass="form-control" placeholder="Ingrese cantidad" />
             </div>
             <asp:Button ID="btnEnviar" runat="server" Text="Enviar pedido" CssClass="btn btn-primary" OnClick="btnPlato_Click" />
              <asp:Button ID="btnActualizar" runat="server" Text="Actualizar Pedido" CssClass="btn btn-primary" OnClick="btnActualizar_Click" />
         </div>

     </div>
 </form>
</body>
</html>
