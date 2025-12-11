<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/Administracion.Master" AutoEventWireup="true" CodeBehind="MeseroPage.aspx.cs" Inherits="AppRestoSoft.Vista.MeseroPage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <link href="css\stylesAdminPage.css" rel="stylesheet" />
         <title>Menu Meseros</title>
     <link rel="icon" type="image/x-icon" href="Logo/iconMesero.png" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="layout-container">
      
            <aside class="sidebar">
                <span class="sidebar-title">Mesero</span>
                <div class="sidebar-menu">

                    <div class="sidebar-button">
                        <asp:Button ID="btnMesas" runat="server" Text="Mesas" CssClass="btn-custom" OnClick="btnMesas_Click" />
                    </div>
                     <div class="sidebar-button">
     <asp:Button ID="btnAsistencia" runat="server" Text="Asistencia" CssClass="btn-custom" OnClick="btnAsistencia_Click" />
 </div>

                </div>
    </aside>


           

         <main class="main-content">
                 <h2>Bienvenido a panel de Cocinero</h2>
    <p>Selecciona una opcion del menu para continuar.</p>
         </main>
        <main class="main-menuEditar">

        </main>
    </div>
</asp:Content>
