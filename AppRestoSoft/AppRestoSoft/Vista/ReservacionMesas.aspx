<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReservacionMesas.aspx.cs" Inherits="AppRestoSoft.Vista.ReservacionMesas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Reservaciones</title>
    <link href="css\stylesReservas.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.4/font/bootstrap-icons.css" />
    <link rel="icon" type="image/x-icon" href="Imagenes/MesaFav.png" />

</head>
<body>
    <form id="form1" runat="server">
        <div class="page-reserva-container">
            <div class="card-page-reserva card-dark-reserva">

                <asp:Panel ID="pnlReserva" runat="server" CssClass="reserva">

                    <h2 class="title-page-reserva">Reserva tu Mesa</h2>
                   <h6 style="color:#c5c5c5;font-size:x-small">Nombre Usuario</h6>
                    <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="input-reserva" ReadOnly="true" ClientIDMode="Static"></asp:TextBox>
                    <h6 style="color:#c5c5c5;font-size:x-small">Fecha Reserva</h6>
                    <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" CssClass="input-reserva" ClientIDMode="Static"></asp:TextBox>
                    <h6 style="color:#c5c5c5;font-size:x-small">Hora Reserva</h6>
                    <asp:TextBox ID="txtHora" runat="server" TextMode="Time" CssClass="input-reserva" ClientIDMode="Static"></asp:TextBox>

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




                                            <button type="button" class=" btn-selecionar-reserva w-100"
                                                data-id='<%# Eval("numeroMesa") %>'
                                                onclick="setMesaSeleccionada(this)">
                                                Seleccionar</button>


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
        <asp:HiddenField ID="hfMesaSeleccionada" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hfIdusuario" runat="server" />






        <div class="page-reserva-container-tabla">
         <div class="card-page-reserva card-dark-reserva">

                <asp:Panel ID="Panel2" runat="server" CssClass="reserva">
                    <div class="row g-3 justify-content-center">
                        <h3>Mis Reservas</h3>
                        <table id="tblReserva" class="table table-striped table-hover mi-tabla">
                            <thead>
                                <tr>
                                    <th>imagen</th>
                                    <th>Fecha</th>
                                    <th>Hora</th>
                                    <th>Mesa</th>
                                    <th>N°Reserva</th>
                                    <th>Capacidad</th>
                                    <th>Función</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptReservas" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td>

                                                <img style="width: 50px; height: 50px; object-fit: cover;"
                                                    src='imagenes\Mesas.png' alt="img" />
                                            </td>
                                            <td><strong></strong><%# Eval("fecha", "{0:yyyy-MM-dd}") %></td>
                                            <td><strong></strong><%# Eval("hora") %></td>
                                            <td><strong></strong><%# Eval("idMesa") %></td>
                                            <td><strong></strong><%# Eval("idReserva") %></td>
                                            <td><strong></strong><%# Eval("capacidad") %></td>
                                            <td>
                                                <button type="button" class="btn btn-warning action-btn-menu me-1"
                                                    data-id='<%# Eval("idMesa") %>'
                                                    data-fecha='<%# Eval("fecha") %>'
                                                    data-hora='<%# Eval("hora") %>'
                                                    data-idreserva='<%# Eval("idReserva") %>'
                                                    data-capacidad='<%# Eval("capacidad") %>'
                                                    onclick="abrirModalEditar(this)">
                                                    <i class="bi bi-pencil"></i>
                                                    <span class="visually-hidden">Editar</span>
                                                </button>

                                             


                                                
                                <button type="button" class="btn btn-danger action-btn-menu me-1"
                                    data-id='<%# Eval("idReserva") %>'
                                    onclick="cargarIdEliminar(this)">
                                    <i class="bi bi-trash"></i>
                                    <span class="visually-hidden">Eliminar</span>
                                </button>



                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </asp:Panel>
            </div>
        </div>


         <div class="modal fade" id="modalEliminar" tabindex="-1" aria-hidden="true">
     <div class="modal-dialog">
         <div class="modal-content">

             <div class="modal-header">
                 <h5 class="modal-title">Eliminar Reserva</h5>
                 <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
             </div>

             <div class="modal-body" style="text-align: center;">

                 <h4>¿Desea eliminar esta reserva?</h4>
              
                 <h6 style="color: red; font-size: smaller">Este cambio sera definitivo e irrevertible si desea continuar pulse "Confirmar" </h6>

                 <asp:Button ID="btnEliminar" runat="server"
                     Style="padding-top: 2px"
                     Text="Confirmar"
                     CssClass="btn btn-danger"
                     OnClick="btnEliminar_Click"
                     UseSubmitBehavior="true" />
             </div>
         </div>
     </div>
 </div>


 <asp:HiddenField ID="hdIdEliminarE" runat="server" ClientIDMode="Static" />

       




        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
        <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.6/js/jquery.dataTables.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.6/js/dataTables.bootstrap5.min.js"></script>


        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
        <script src="js\Reservas.js"></script>
        <script src="file:///c:\users\zorro\downloads\reserva%20cambios\apprestosoft\apprestosoft\vista\js\Reservas.js"></script>
          
    </form>
</body>
</html>
