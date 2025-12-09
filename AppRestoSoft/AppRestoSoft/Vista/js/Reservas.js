


$(document).ready(function () {
    $('#tblReserva').DataTable({
        "pageLength": 4,
        "lengthChange": false,
        "info": true,
        "autoWidth": false,
    });
});

function abrirModalEditar(btn) {


    var idMesa = btn.getAttribute('data-id');
    var fecha = btn.getAttribute('data-fecha');
    var hora = btn.getAttribute('data-hora');
    var capacidad = btn.getAttribute('data-capacidad');
    var idReserva = btn.getAttribute('data-idreserva');

    var urlDestino = 'ReservacionMesasE.aspx';
    var urlCompleta = urlDestino +
        '?id=' + encodeURIComponent(idMesa) +
        '&fecha=' + encodeURIComponent(fecha) +
        '&hora=' + encodeURIComponent(hora) +
        '&idReserva=' + encodeURIComponent(idReserva) +
        '&capacidad=' + encodeURIComponent(capacidad);

    window.location.href = urlCompleta;

}









function cargarIdEliminar(btn) {

    var id = btn.getAttribute("data-id");


    document.getElementById("hdIdEliminarE").value = id || "";


    var modal = new bootstrap.Modal(document.getElementById("modalEliminar"));
    modal.show();

}




function setMesaSeleccionada(btn) {
    var idMesa = btn.getAttribute("data-id");
    document.getElementById("hfMesaSeleccionada").value = idMesa;

}

