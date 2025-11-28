<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RegisEmpleado.aspx.cs" Inherits="AppRestoSoft.Vista.RegisEmpleado" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Registro Empleados</title>
</head>


<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg px-3">
            <a class="navbar-brand" href="Inicio.aspx">
                <img src="/vista/logo/logo.jpg" alt="Logo" width="160" height="160" />

                <div class="container">
                    <div class="tittle">Registro</div>
                    <form id="form-validation" novalidate>
                        <div class="form-group">
                            <span>Nombre</span>
                            <input type="text" placeholder="Ingrese nombre" required />
                            <small>Por favor ingrese Nombre</small>
                        </div>
                        <div class="form-group">
                            <span>apellido</span>
                            <input type="text" placeholder="Ingrese apellido" required />
                            <small>Por favor ingrese su Apellido</small>
                        </div>
                        <div class="form-group">
                            <span>documento</span>
                            <input type="text" placeholder="Ingrese documento" required />
                            <small>Por favor ingrese su Documento</small>
                        </div>
                        <div class="form-group">
                            <span>Telefono</span>
                            <input type="number" placeholder="Ingrese Telefono" required />
                            <small>Por favor ingrese telefono</small>
                        </div>
                        <div class="form-group">
                            <span>email</span>
                            <input type="email" placeholder="Ingrese email" required />
                            <small>Por favor ingrese su Email</small>
                        </div>
                        <div class="form-group">
                            <span>Confirmar Contraseña</span>
                            <input type="password" placeholder="Ingrese contraseña" required />
                            <small>Por favor confirmar contraseña</small>
                        </div>
                        <div class="button">
                            <input type="submit" value="Registrarse" />
                        </div>
                    </form>

                </div>
        </nav>














    </form>
</body>
</html>
