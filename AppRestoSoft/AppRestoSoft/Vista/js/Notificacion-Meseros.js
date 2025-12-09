var contadorPedidos = 0;

$(function () {
    var hub = $.connection.mesaHub;

    // Función que recibe notificaciones del servidor
    hub.client.nuevoPedido = function (idPedido, idMesa) {
        contadorPedidos++;
        actualizarContador();

        // Mensaje simple con botón para cambiar estado
        var mensaje = `
            <div class="noti-mensaje mb-2 p-2 border rounded" data-idpedido="${idPedido}">
                <strong>Mesa: ${idMesa}</strong><br/>
                Pedido: ${idPedido}<br/>
                <button class="btn btn-sm btn-success btn-cambiar-estado" data-id="${idPedido}" data-mesa="${idMesa}">Recogido</button>
            </div>`;
        $("#noti-list").prepend(mensaje);
    };

    // Iniciar SignalR
    $.connection.hub.start()
        .done(function () { console.log("SignalR conectado (Notificaciones)"); })
        .fail(function (err) { console.error("Error SignalR:", err); });

    function actualizarContador() {
        $("#notificacion-count").text(contadorPedidos);
        $("#notificacion-count").toggle(contadorPedidos > 0);
    }

    // Botón marcar como recogido / cambiar estado
    $(document).on("click", ".btn-cambiar-estado", function () {
        var idPedido = $(this).data("id");
        var idMesa = $(this).data("mesa");

        // Quitar mensaje de la lista
        $(this).closest(".noti-mensaje").remove();
        contadorPedidos--;
        actualizarContador();

        // Llamada al servidor para actualizar estado
        $.post("/Vista/ActualizarEstadoPedido.aspx", { idPedido: idPedido, nuevoEstado: 4 }, function () {
            console.log("Pedido " + idPedido + " actualizado a recogido.");
        });

        // Opcional: actualizar la mesa visual en el repeater si quieres
        // $(".card-mesa[data-mesa='" + idMesa + "']").find(".estado-mesa").text("DISPONIBLE");
    });

    // Mostrar/ocultar panel de notificaciones
    $("#notificacionIcon").click(function () {
        $("#notificacionPanel").toggle();
    });

    actualizarContador();
});
