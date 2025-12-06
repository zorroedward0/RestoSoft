<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReservacionMesas.aspx.cs" Inherits="AppRestoSoft.Vista.ReservacionMesas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Reservaciones</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="icon" type="image/x-icon" href="Imagenes/MesaFav.png" />
    <link href="css\stylesReservas.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-reserva-container">
            <div class="card-page-reserva card bg-dark text-white shadow-lg">

                <asp:Panel ID="pnlReserva" runat="server" CssClass="reserva">

                    <h2 class="title-page-reserva">Reserva tu Mesa</h2>

                    <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="input-reserva" ReadOnly="true"></asp:TextBox>

                    <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" CssClass="input-reserva"></asp:TextBox>

                    <asp:TextBox ID="txtHora" runat="server" TextMode="Time" CssClass="input-reserva"></asp:TextBox>

                    <h4 class="text-page-reserva">Selecciona tu Mesa</h4>

                    <div class="row g-3 justify-content-center">
                        <asp:Repeater ID="rptMesas" runat="server">
                            <ItemTemplate>
                                <div class="col-6 col-md-4">
                                    <div class="card mesa-card shadow-sm">

                                        <img src='imagenes\Mesas.png'
                                            class="card-img-top mesa-img" />

                                        <div class="div-card-body text-center">
                                            <h5 class="card-title"><%# Eval("numeroMesa") %></h5>
                                            <p class="card-text">Capacidad: <%# Eval("capacidad") %></p>




                                            <button type="button" class="btn btn-selecionar-reserva w-100"
                                                data-id='<%# Eval("numeroMesa") %>'
                                                onclick="setMesaSeleccionada(this)">
                                                Selecionar</button>


                                        </div>

                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <div class="div-btn-reserva">
                        <asp:Button ID="btnReservar" runat="server" Text="Reservar" CssClass="btn-page-reserva" OnClick="btnReservar_Click" />
                    </div>

                </asp:Panel>

            </div>
        </div>
        <asp:HiddenField ID="hfMesaSeleccionada" runat="server" />
        <asp:HiddenField ID="hfIdusuario" runat="server" />




        <div class="page-reserva-container">
            <div class="card-page-reserva card bg-dark text-white shadow-lg">

                <asp:Panel ID="Panel1" runat="server" CssClass="reserva">
                    <div class="row g-3 justify-content-center">
                          <h3>Mis Reservas</h3>
                        <asp:Repeater ID="rptReservas" runat="server">
                            <ItemTemplate>
                                <div class="col-6 col-md-4">
                                    <div class="card mesa-card shadow-sm">
                                      
                                        <img src='imagenes\Mesas.png'
                                            class="card-img-top mesa-img" />

                                        <div class="div-card-body body-card-reserva text-center">
                                            <strong>Fecha:</strong> <%# Eval("fecha", "{0:yyyy-MM-dd}") %><br />
                                            <strong>Hora:</strong> <%# Eval("hora") %><br />
                                            <strong>Mesa:</strong> <%# Eval("idMesa") %><br />

                                        </div>

                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </asp:Panel>
            </div>
        </div>






        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

        <script>
            function setMesaSeleccionada(btn) {
                var idMesa = btn.getAttribute("data-id");
                document.getElementById('<%= hfMesaSeleccionada.ClientID %>').value = idMesa;
            }
        </script>
    </form>
</body>
</html>
