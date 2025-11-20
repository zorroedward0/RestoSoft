<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="asistencia.aspx.cs" Inherits="asistenciaN.Vista.asistencia" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Registro de Asistencia</title>
</head>
<body>

    <form id="form1" runat="server">
        <div>
            <h2>Control de asistencia</h2>

<label>Documento del Empleado</label>
<asp:TextBox ID="txtDocumento" runat="server" CssClass="form-control"></asp:TextBox>
<br />

<asp:Button ID="btnEntrada" runat="server" 
    Text="Registrar Entrada" CssClass="btn btn-success" 
    OnClick="btnEntrada_Click" />

<asp:Button ID="btnSalida" runat="server" 
    Text="Registrar Salida" CssClass="btn btn-danger" 
    OnClick="btnSalida_Click" />

<br /><br />

<asp:Label ID="lblMensaje" runat="server" ForeColor="Green"></asp:Label>
        </div>
    </form>
</body>
</html>
