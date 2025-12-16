<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MenuPlatos.aspx.cs" Inherits="AppRestoSoft.Vista.MenuPlatos" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>Listado Platos</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.4/font/bootstrap-icons.css" />

    <link rel="stylesheet" href="https://cdn.datatables.net/1.13.6/css/dataTables.bootstrap5.min.css" />

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/sweetalert2@11/dist/sweetalert2.min.css">
    <link href="css\stylesMenuPlatos.css" rel="stylesheet" />

</head>
<body  style="background-color:#FFF8E1">
    <form id="form1" runat="server" class="container py-4">
        <nav class="navbar navbar-expand-lg px-3 "  style="background-color:#FFF8E1">
            <div class="nav-boton-contenedor">
                <asp:LinkButton ID="lkVolver" runat="server" CssClass="btn-dorado" OnClick="lkVolver_Click">
            <i class="bi bi-arrow-left"></i>
                </asp:LinkButton>
            </div>
        </nav>


        <h3 style="padding-top: 2px">Menu Platos</h3>

        <div class="mb-3">


            <button type="button" class="btn btn-warning "
                onclick="abrirModalCrear(this)">
                Registrar Plato</button>
        </div>

        <table id="tblPlatos" class="table table-striped table-hover">
            <thead>
                <tr>
                    <th>Referencia</th>
                    <th>Imagen</th>
                    <th>Nombre</th>
                    <th>Descripción</th>
                    <th>Precio</th>
                    <th>Especial</th>
                    <th>Disponible</th>
                    <th>N°Categoria</th>
                    <th>Categoria</th>
                    <th>Función</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptPlatos" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("idPlato") %></td>
                            <td>
                                <img class="img-small-menu"
                                    src='<%# string.IsNullOrEmpty(Convert.ToString(Eval("imagen"))) 
                 ? "/img/default.png" 
                 : Eval("imagen") %>'
                                    alt="img" />
                            </td>
                            <td><%# Eval("nombrePlato") %></td>
                            <td><%# Eval("descripcion") %></td>
                            <td><%# Eval("precio") %></td>
                            <td><%# Eval("especial") %></td>
                            <td><%# Eval("disponible") %></td>
                            <td><%# Eval("idPlatoCategoria") %></td>
                            <td><%# Eval("platoCategoria") %></td>
                            <td>
                                <button type="button" class="btn btn-warning action-btn-menu me-1"
                                    data-id='<%# Eval("idPlato") %>'
                                    data-nombre='<%# Eval("nombrePlato") %>'
                                    data-descripcion='<%# Eval("descripcion") %>'
                                    data-precio='<%# Eval("precio") %>'
                                    data-imagen='<%# Eval("imagen") %>'
                                    data-especial='<%# Eval("especial") %>'
                                    data-disponible='<%# Eval("disponible") %>'
                                    data-idplatocategoria='<%# Eval("idPlatoCategoria") %>'
                                    data-platocategoria='<%# Eval("platoCategoria") %>'
                                    onclick="abrirModalEditar(this)">
                                    <i class="bi bi-pencil"></i>
                                    <span class="visually-hidden">Editar</span>
                                </button>


                                <button type="button" class="btn btn-danger action-btn-menu me-1"
                                    data-id='<%# Eval("idPlato") %>'
                                    data-nombre='<%# Eval("nombrePlato") %>'
                                    data-imagen='<%# Eval("imagen") %>'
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


        <div class="modal fade" id="modalEditar" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">Editar Plato</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                    </div>

                    <div class="modal-body">
                        <h7>Referencia</h7>
                        <asp:TextBox ID="txtIdPlato" runat="server" CssClass="form-control mb-2" ReadOnly="true" />
                        <h7>Nombre</h7>
                        <asp:TextBox ID="txtNombrePlato" runat="server" CssClass="form-control mb-2" />
                        <h7>Descripcion</h7>
                        <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control mb-2" TextMode="MultiLine" />
                        <h7>Precio</h7>
                        <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control mb-2" />
                        <h7>Categoria</h7>
                        <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-select mb-2" ClientIDMode="Static"></asp:DropDownList>

                        <h7>Plato Representativo</h7>
                        <asp:DropDownList ID="ddlEspecial" runat="server" CssClass="form-select mb-2">
                            <asp:ListItem Value="true">Sí</asp:ListItem>
                            <asp:ListItem Value="false">No</asp:ListItem>
                        </asp:DropDownList>
                        <h7>Disponible</h7>
                        <asp:DropDownList ID="ddlDisponible" runat="server" CssClass="form-select mb-2">
                            <asp:ListItem Value="true">Disponible</asp:ListItem>
                            <asp:ListItem Value="false">No Disponible</asp:ListItem>
                        </asp:DropDownList>
                        <div style="text-align: center">
                            <h6 style="padding-bottom: 2px">Imagen Actual</h6>
                        </div>
                        <asp:Image ID="imgPreview" runat="server" CssClass="img-thumbnail mt-2"
                            Style="width: 120px; height: 120px; padding-bottom: 2px; display: block; max-width: 120px; margin-bottom: 10px; margin-left: auto; margin-right: auto; object-fit: cover; object-position: 50% 30%;" ImageUrl="image.jpg" />
                        <h7>Subir nueva imagen</h7>
                        <asp:FileUpload ID="fuImagenNueva" runat="server" CssClass="form-control mt-3" />
                        <asp:HiddenField ID="hfIdPlato" runat="server" />
                    </div>

                    <div class="modal-footer">
                        <asp:Button ID="btnEditarPlato" runat="server"
                            Text="Guardar Cambios"
                            CssClass="btn btn-primary"
                            OnClick="btnEditarPlato_Click"
                            UseSubmitBehavior="true" />
                    </div>



                </div>

            </div>
        </div>
        <asp:HiddenField ID="hfImagen" runat="server" />



        <div class="modal fade" id="modalEliminar" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">Eliminar Plato</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                    </div>

                    <div class="modal-body" style="text-align: center;">

                        <asp:HiddenField ID="hdIdEliminar" runat="server" />

                        <h4>¿Desea eliminar este plato del menu?</h4>

                        <h7>Nombre</h7>
                        <asp:TextBox ID="txtNombreEliminar" runat="server" CssClass="form-control mb-2" ReadOnly="true" BorderStyle="none" Style="font-family: Cooper; font-size: medium; text-align: center" />
                        <asp:Image ID="imgEliminar" runat="server" CssClass="img-thumbnail mt-2"
                            Style="width: 120px; height: 120px; padding-bottom: 2px; display: block; max-width: 120px; margin-bottom: 10px; margin-left: auto; margin-right: auto; object-fit: cover; object-position: 50% 30%;"
                            ImageUrl="image.jpg" />
                        <h6 style="color: grey; font-size: smaller">Este cambio sera definitivo e irrevertible si desea continuar pulse "Confirmar" </h6>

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


        <asp:HiddenField ID="hdIdEliminarE" runat="server" />



        <div class="modal fade" id="modalCrear" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">Registrar Plato</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                    </div>

                    <div class="modal-body">

                        <h7>Nombre</h7>
                        <asp:TextBox ID="txtNombrePlatoC" runat="server" CssClass="form-control mb-2" />
                        <h7>Descripcion</h7>
                        <asp:TextBox ID="txtDescripcionC" runat="server" CssClass="form-control mb-2" TextMode="MultiLine" />
                        <h7>Precio</h7>
                        <asp:TextBox ID="txtPrecioC" runat="server" CssClass="form-control mb-2" />
                        <h7>Plato Representativo</h7>
                        <asp:DropDownList ID="ddlEspecialC" runat="server" CssClass="form-select mb-2">
                            <asp:ListItem Value="true">Sí</asp:ListItem>
                            <asp:ListItem Value="false">No</asp:ListItem>
                        </asp:DropDownList>
                        <h7>Disponible</h7>
                        <asp:DropDownList ID="ddlDisponibleC" runat="server" CssClass="form-select mb-2">
                            <asp:ListItem Value="true">Disponible</asp:ListItem>
                            <asp:ListItem Value="false">No Disponible</asp:ListItem>
                        </asp:DropDownList>
                        <h7>Categoria</h7>
                        <asp:DropDownList ID="ddlCategoriaC" runat="server" CssClass="form-select mb-2" ClientIDMode="Static"></asp:DropDownList>
                        <div style="text-align: center">
                            <h6 style="padding-bottom: 2px">Imagen Actual</h6>
                        </div>
                        <asp:Image ID="imgPreviewC" runat="server" CssClass="img-thumbnail mt-2"
                            Style="width: 120px; height: 120px; padding-bottom: 2px; display: block; max-width: 120px; margin-bottom: 10px; margin-left: auto; margin-right: auto; object-fit: cover; object-position: 50% 30%;" ImageUrl="image.jpg" />
                        <h7>Subir nueva imagen</h7>
                        <asp:FileUpload ID="fuImagenNuevaC" runat="server" CssClass="form-control mt-3" />
                    </div>

                    <div class="modal-footer">
                        <asp:Button ID="btnCrearPlato" runat="server"
                            Text="Guardar Cambios"
                            CssClass="btn btn-primary"
                            OnClick="btnCrearPlato_Click"
                            UseSubmitBehavior="true" />
                    </div>



                </div>

            </div>
        </div>




        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
        <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
        <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.6/js/jquery.dataTables.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.6/js/dataTables.bootstrap5.min.js"></script>





        <script type="text/javascript">
            var txtIdPlatoId = '<%= txtIdPlato.ClientID %>';
            var txtNombrePlatoId = '<%= txtNombrePlato.ClientID %>';
            var txtDescripcionId = '<%= txtDescripcion.ClientID %>';
            var txtPrecioId = '<%= txtPrecio.ClientID %>';
            var ddlEspecialId = '<%= ddlEspecial.ClientID %>';
            var ddlDisponibleId = '<%= ddlDisponible.ClientID %>';
            var imgPreviewId = '<%= imgPreview.ClientID %>';
            var hfIdPlatoId = '<%= hfIdPlato.ClientID %>';
            var hfImagenId = '<%= hfImagen.ClientID %>';
            var txtNombrePlatoCId = '<%= txtNombrePlatoC.ClientID %>';
            var txtDescripcionCId = '<%= txtDescripcionC.ClientID %>';
            var txtPrecioCId = '<%= txtPrecioC.ClientID %>';
            var ddlEspecialCId = '<%= ddlEspecialC.ClientID %>';
            var ddlDisponibleCId = '<%= ddlDisponibleC.ClientID %>';
            var imgPreviewCId = '<%= imgPreviewC.ClientID %>';
            var hdIdEliminarId = '<%= hdIdEliminar.ClientID %>';
            var txtNombreEliminarId = '<%= txtNombreEliminar.ClientID %>';
            var imgEliminarId = '<%= imgEliminar.ClientID %>';
            var hdIdEliminarEId = '<%= hdIdEliminarE.ClientID %>';
        </script>
        <script src="js\Crud-Menu.js"></script>
    </form>
</body>
</html>
