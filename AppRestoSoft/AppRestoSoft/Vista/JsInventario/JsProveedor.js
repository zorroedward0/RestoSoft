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