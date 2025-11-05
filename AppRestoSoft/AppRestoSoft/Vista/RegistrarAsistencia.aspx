<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegistrarAsistencia.aspx.cs" Inherits="AppRestoSoft.Vista.RegistrarAsistencia" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Registro de Asistencia</title>
</head>
<body>

    <form id="form1" runat="server">

        <div style="width:400px;margin:auto;margin-top:40px;padding:20px;border:1px solid #ccc;border-radius:8px;">
            <h3>Registrar Asistencia</h3>

            <label>Identificación del empleado:</label>
            <asp:TextBox ID="txtIdEmpleado" runat="server" CssClass="form-control"></asp:TextBox>

            <br />

            <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" OnClick="btnRegistrar_Click" />

            <br /><br />

            <asp:Label ID="lblMensaje" runat="server" ForeColor="Blue"></asp:Label>

        </div>

    </form>

</body>
</html>
