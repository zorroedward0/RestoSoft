<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="asistencia.aspx.cs" Inherits="asistenciaN.Vista.asistencia" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Registro de Asistencia</title>
<link href="css\asistencia.css" rel="stylesheet" />
    <link rel="icon" type="image/x-icon" href="Logo/iconLogin.png" />

</head>
<body>
<form id="form1" runat="server" class="form-asistencia">

    <div class="container">

        <h2>Control de asistencia</h2>

        <label>Documento del Empleado</label>
        <asp:TextBox ID="txtDocumento" runat="server" AutoPostBack="true"
            OnTextChanged="txtdocumento_TextChanged" CssClass="form-control"></asp:TextBox>

        <div class="datos-container">

            <div class="dato-col nombre">
                <label>Nombre:</label>
                <asp:Label ID="lblNombre" runat="server" CssClass="Nombre"></asp:Label>
            </div>

            <div class="dato-col apellido">
                <label>Apellido:</label>
                <asp:Label ID="lblApellido" runat="server" CssClass="Apellido"></asp:Label>
            </div>

            <div class="dato-col documento">
                <label>Documento:</label>
                <asp:Label ID="lblDocumento" runat="server" CssClass="Documento"></asp:Label>
            </div>

            <div class="dato-col telefono">
                <label>Teléfono:</label>
                <asp:Label ID="lblTelefono" runat="server" CssClass="Telefono"></asp:Label>
            </div>

            <div class="dato-col correo">
                <label>Correo:</label>
                <asp:Label ID="lblCorreo" runat="server" CssClass="Correo"></asp:Label>
            </div>

            <div class="dato-col estado">
                <label>Estado:</label>
                <asp:Label ID="lblEstado" runat="server" CssClass="Estado"></asp:Label>
            </div>


        </div>

        <asp:Button ID="btnAsistencia" runat="server" 
            Text="Registrar Entrada" 
            CssClass="btnAsistencia" 
            OnClick="btnAsistencia_Click" />

        <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>

    </div>
    <div class="datos-container">
    ...
</div>

    <asp:Image ID="imgEmpleado" runat="server" CssClass="foto" Visible="True" GenerateEmptyAlternateText="True" />

    

    

</form>

<script src="Asistencia.js"></script>
</body>
</html>
