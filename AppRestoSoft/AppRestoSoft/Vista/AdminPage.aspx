<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/Administracion.Master" AutoEventWireup="true" CodeBehind="AdminPage.aspx.cs" Inherits="AppRestoSoft.Vista.AdminPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="css\stylesAdminPage.css" rel="stylesheet" />
    <title>Menu Administrador</title>
    <link rel="icon" type="image/x-icon" href="Logo/iconAdmin.png" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="layout-container">

        <aside class="sidebar">
            <span class="sidebar-title">Administrador</span>
            <div class="sidebar-menu">

                <div class="sidebar-button">
                    <asp:Button ID="btnModificarMenu" runat="server" Text="Menu platos" CssClass="btn-custom" OnClick="btnModificarMenu_Click" />
                </div>

                <div class="sidebar-button">
                    <asp:Button ID="btnMesas" runat="server" Text="Mesas" CssClass="btn-custom" OnClick="btnMesas_Click" />
                </div>

                <div class="sidebar-button">
                    <asp:Button ID="btnAsistencia" runat="server" Text="Asistencia" CssClass="btn-custom" OnClick="btnAsistencia_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnEnviarCocina" runat="server" Text="Cocina" CssClass="btn-custom" OnClick="btnEnviarCocina_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnRegitroE" runat="server" Text="Registro Empleado" CssClass="btn-custom" OnClick="btnRegitro_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnEditarEmpleado" runat="server" Text="Editar empleado" CssClass="btn-custom" OnClick="btnEditarEmpleado_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnMenuProovedores" runat="server" Text="Menu proovedores" CssClass="btn-custom" OnClick="btnMenuProovedores_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnMenuInsumos" runat="server" Text="Menu insumos" CssClass="btn-custom" OnClick="btnMenuInsumos_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnReporteCocina" runat="server" Text="Reportes Cocina" CssClass="btn-custom" OnClick="btnReporteCocina_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnReporteFactura" runat="server" Text="Reportes Facturas" CssClass="btn-custom" OnClick="btnReporteFactura_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnReporteAsistencia" runat="server" Text="Reportes Asistencia" CssClass="btn-custom" OnClick="btnReporteAsistencia_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnReporteInsumos" runat="server" Text="Reportes Insumos" CssClass="btn-custom" OnClick="btnReporteInsumos_Click" />
                </div>
                <div class="sidebar-button">
                    <asp:Button ID="btnListaReservas" runat="server" Text="Menu Reservas" CssClass="btn-custom" OnClick="btnListaReservas_Click" />
                </div>


            </div>
        </aside>





        <main class="main-content">
               <h2>Bienvenido a panel de Administrador</h2>
    <p>Selecciona una opcion del menu para continuar.</p>
        </main>
        <main class="main-menuEditar">
        </main>
    </div>

</asp:Content>
