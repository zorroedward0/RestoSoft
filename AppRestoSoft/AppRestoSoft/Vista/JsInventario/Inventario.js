$(document).ready(function () {
    $('#tblInsumos').DataTable({
        "pageLength": 15,
        "lengthChange": false,
        "info": true,
        "autoWidth": false
    });
});


function abrirModalEntrada(btn) {
    var id = $(btn).data('id');

    $("#<%=hfIdInsumoEntrada.ClientID%>").val(id);
    $("#<%=txtNombreEntrada.ClientID%>").val("");
    $("#<%=txtUnidadEntrada.ClientID%>").val("");
    $("#<%=txtCantidadEntrada.ClientID%>").val("");
    $("#<%=txtProveedorEntrada.ClientID%>").val("");

    var modal = new bootstrap.Modal(document.getElementById("modalEntrada"));
    modal.show();
}


function abrirModalSalida(btn) {
    var id = $(btn).data('id');
    var nombre = $(btn).data('nombre');

    $("#<%=hfIdInsumoSalida.ClientID%>").val(id);
    $("#lblNombreEliminar").text(nombre);

    var modal = new bootstrap.Modal(document.getElementById("modalSalida"));
    modal.show();
}


function abrirModalAjuste(btn) {
    var id = $(btn).data('id');
    var nombre = $(btn).data('nombre');
    var medida = $(btn).data('medida');
    var cantidad = $(btn).data('cantidad');
    var estado = $(btn).data('estado');
    var proveedor = $(btn).data('proveedor');

    $("#<%=hfIdInsumoAjuste.ClientID%>").val(id);
    $("#<%=txtNombreAjuste.ClientID%>").val(nombre);
    $("#<%=txtUnidadAjuste.ClientID%>").val(medida);
    $("#<%=txtNuevoStock.ClientID%>").val(cantidad);
    $("#<%=txtEstadoAjuste.ClientID%>").val(estado);
    $("#<%=txtProveedorAjuste.ClientID%>").val(proveedor);

    var modal = new bootstrap.Modal(document.getElementById("modalAjuste"));
    modal.show();
}

