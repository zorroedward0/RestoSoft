<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/Administracion.Master" AutoEventWireup="true" CodeBehind="AdminPage.aspx.cs" Inherits="AppRestoSoft.Vista.AdminPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="css\stylesAdminPage.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="layout-container">
        <form runat="server">
            <aside class="sidebar">
                <span class="sidebar-title">AdminLTE 4</span>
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
                        <asp:Button ID="btnMenuProovedores" runat="server" Text="Menu proovedores" CssClass="btn-custom" OnClick="btnMenuProovedores_Click" />
                    </div>
                    <div class="sidebar-button">
                        <asp:Button ID="btnMenuInsumos" runat="server" Text="Menu insumos" CssClass="btn-custom" OnClick="btnMenuInsumos_Click" />
                    </div>
                    <div class="sidebar-button">
                        <asp:Button ID="btnEditarEmpleado" runat="server" Text="Menu insumos" CssClass="btn-custom" OnClick="btnEditarEmpleado_Click" />
                    </div>

                </div>
    </aside>


           

            </form>
         <main class="main-content">
             <h2>Welcome to the Admin Panel</h2>
             <p>Select an option from the sidebar to begin.</p>
         </main>
        <main class="main-menuEditar">

        </main>
    </div>

</asp:Content>