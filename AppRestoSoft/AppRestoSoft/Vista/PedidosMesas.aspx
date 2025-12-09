<%@ Page Title="" Language="C#" MasterPageFile="~/Vista/PedidoMesa.Master" AutoEventWireup="true" CodeBehind="PedidosMesas.aspx.cs" Inherits="AppRestoSoft.Vista.PedidosMesas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div id="notificacionPanel" class="noti-panel">
        <h5>Notificaciones</h5>
        <div id="noti-list"></div>
    </div>
    <div id="notificacionIcon"><i class="fa fa-bell fa-2x"></i><span id="notificacion-count">0</span></div>


    <div class="pagina-pedidos">
        <div class="container mt-4">
            <div class="row">
                <asp:Repeater ID="RptMesas" runat="server" OnItemDataBound="estadoMesas">
                    <ItemTemplate>
                        <div class="col-md-3 mb-4">
                            <div class="card card-mesa h-100" data-mesa="<%# Eval("numeroMesa") %>">
                                <h5 class="card-title mesa-title">Mesa Nº <%# Eval("numeroMesa") %></h5>
                                <asp:Image runat="server" ImageUrl="~/Vista/Imagenes/mesas.png" CssClass="card-img-top mesa-img" />
                                <div class="card-body d-flex flex-column text-align-item-center">
                                    <asp:Label ID="lblEstado" runat="server" CssClass="estado-mesa" ClientIDMode="Static" data-label="true"></asp:Label>
                                    <p class="capacidad">Capacidad: <%# Eval("capacidad") %></p>
                                    <asp:Button ID="btnEstado" CssClass="btn btn-seleccionar" runat="server" Text="Seleccionar" OnClick="Click_btnEstado" ClientIDMode="Static" data-btn="true" CommandArgument='<%# Eval("numeroMesa") %>' />
                                    <asp:Button ID="btnExtra" CssClass="btn btn-opciones mt-2" runat="server" Text="Opciones Mesa" OnClick="btnExtra_Click" CommandArgument='<%# Eval("numeroMesa") %>' />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
    <asp:Button ID="btnCambiarEstado" runat="server" Text="CambiarEstado" OnClick="btnCambiarEstado_Click" />
    <script type="text/javascript">
        var idEmpleadoCliente = '<%= idEmpleado %>';
    </script>

</asp:Content>
