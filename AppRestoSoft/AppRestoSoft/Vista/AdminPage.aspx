<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/Administracion.Master" AutoEventWireup="true" CodeBehind="AdminPage.aspx.cs" Inherits="AppRestoSoft.Vista.AdminPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="layout-container">

        <aside class="sidebar">
            <span class="sidebar-title">AdminLTE 4</span>
            <ul class="sidebar-menu">
                <li class="sidebar-item">
                    <a href="#" class="sidebar-link active">
                        <i class="fas fa-home"></i>
                        <span>Dashboard</span>
                    </a>
                </li>
                <li class="sidebar-item">
                    <a href="#" class="sidebar-link">
                        <i class="fas fa-paint-brush"></i>
                        <span>Theme Generator</span>
                    </a>
                </li>
                <li class="sidebar-item">
                    <a href="#" class="sidebar-link">
                        <i class="fas fa-chart-bar"></i>
                        <span>Reports</span>
                    </a>
                </li>
            </ul>
        </aside>


        <main class="main-content">
            <h2>Welcome to the Admin Panel</h2>
            <p>Select an option from the sidebar to begin.</p>
        </main>
    </div>

</asp:Content>

