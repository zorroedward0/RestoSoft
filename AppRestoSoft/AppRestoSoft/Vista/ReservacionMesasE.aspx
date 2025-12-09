<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReservacionMesasE.aspx.cs" Inherits="AppRestoSoft.Vista.ReservacionMesasE" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
   <title>Editar Reservacion</title>
   <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
   <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.4/font/bootstrap-icons.css" />

   <link rel="icon" type="image/x-icon" href="Imagenes/MesaFav.png" />
    <link href="css\stylesReservasE.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
       <div class="modal-replacement-container d-flex justify-content-center align-items-center">
    
    <div class="modal-content-fake shadow-lg p-4"> 
        
        <div class="modal-header-fake">
            <h5 class="modal-title">Cambiar Reserva</h5>
        </div>

        <div class="modal-body">
            <h6 style="color:#c5c5c5;font-size:smaller">N°Reserva</h6>
            <asp:TextBox ID="txtidReserva" runat="server"  CssClass="input-reserva" ClientIDMode="Static" ReadOnly="true" />
            <h6 style="color:#c5c5c5;font-size:smaller">fecha</h6>
            <asp:TextBox ID="txtFechaE" runat="server" TextMode="Date" CssClass="input-reserva" ClientIDMode="Static" />
            <h6 style="color:#c5c5c5;font-size:smaller">Hora</h6>
            <asp:TextBox ID="txtHoraE" runat="server" CssClass="input-reserva" TextMode="Time" ClientIDMode="Static" />

            <div class="d-flex align-items-center justify-content-center mt-3">
                
            </div>

            <h4 class="text-page-reserva">Selecciona tu Mesa</h4>

            <div class="form-control mb-2 container-r">
                <div class="mesa-grid container-r">
                    <asp:Repeater ID="rptMesasE" runat="server" OnItemDataBound="estadoMesas">
                        <ItemTemplate>
                            <div class="mesa-card-container">
                                <div class="card mesa-card shadow-sm">
                                    <img src='imagenes\Mesas.png' class="card-img-top mesa-img" />
                                    <div class="div-card-body text-center">
                                        <h5 class="card-title"><%# Eval("numeroMesa") %></h5>
                                        <p class="card-text">Capacidad: <%# Eval("capacidad") %></p>
                                       <asp:Button ID="btnSeleccionarM" runat="server"
    CommandArgument='<%# Eval("numeroMesa") %>'
    OnClick="btnSeleccionarM_Click"
    Text="Seleccionar"
    CssClass="btn btn-selecionar-reserva w-100"
/>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
            
            <div class="modal-footer-fake">
                <asp:Button ID="btnEditarReserva" runat="server"
                    Text="Guardar Cambios"
                    CssClass="btn btn-primary"
                    UseSubmitBehavior="true" OnClick="btnEditarReserva_Click" />
            </div>
        </div>
    </div>
</div>
    
<asp:HiddenField ID="hfIdusuario" runat="server" />
<asp:HiddenField ID="hfIdReserva" runat="server" ClientIDMode="Static" />
<asp:HiddenField ID="hfMesaSeleccionadaE" runat="server" ClientIDMode="Static" />
<asp:HiddenField ID="hfMesaSeleccionadaS" runat="server" ClientIDMode="Static" />
<script src="js\ReservasE.js"></script>
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
 }
    </form>
</body>
</html>
