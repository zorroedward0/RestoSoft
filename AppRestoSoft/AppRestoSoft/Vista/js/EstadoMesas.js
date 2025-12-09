var contadorPedidos = 0;

$(function () {

    var idEmpleado = typeof idEmpleadoCliente !== "undefined" ? idEmpleadoCliente : "1";

    $.connection.hub.qs = { idEmpleado: idEmpleado };

    var hub = $.connection.mesaHub;


    hub.client.nuevoPedido = function (idPedido, idMesa) {
        contadorPedidos++;
        actualizarContador();

        var mensaje = `
            <div class="noti-mensaje mb-2 p-2 border rounded" data-idpedido="${idPedido}">
                <strong>Mesa: ${idMesa}</strong><br/>
                Pedido: ${idPedido}<br/>
                <button class="btn btn-sm btn-success btn-cambiar-estado" data-id="${idPedido}" data-mesa="${idMesa}">Recogido</button>
            </div>`;
        $("#noti-list").prepend(mensaje);
    };


    hub.client.actualizarMesa = function (numeroMesa, nuevoEstado) {
        var card = $(`[data-mesa='${numeroMesa}']`);
        if (!card.length) return;

        var lbl = card.find("[data-label='true']");
        var btn = card.find("[data-btn='true']");

        if (nuevoEstado == 1) {
            lbl.text("DISPONIBLE").removeClass("EstadoNoDisponible").addClass("EstadoDisponible");
            btn.text("Seleccionar").prop("disabled", false).removeClass("disabled");
        } else {
            lbl.text("NO DISPONIBLE").removeClass("EstadoDisponible").addClass("EstadoNoDisponible");
            btn.text("Ocupado").prop("disabled", true).addClass("disabled");
        }
    };

    function actualizarContador() {
        $("#notificacion-count").text(contadorPedidos);
        $("#notificacion-count").toggle(contadorPedidos > 0);
    }

 
    $(document).on("click", ".btn-cambiar-estado", function () {

        let idPedido = $(this).data("id");


        $(this).closest(".noti-mensaje").remove();
        contadorPedidos--;
        actualizarContador();

        cambiarEstadoPedido(idPedido, 4);
    });

    function cambiarEstadoPedido(idPedido, nuevoEstado) {
        $.ajax({
            type: "POST",
            url: "/Vista/PedidosMesas.aspx/CambiarEstadoPedido",
            data: JSON.stringify({ idPedido: idPedido, nuevoEstado: nuevoEstado }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function () {
                console.log("Pedido " + idPedido + " actualizado a estado " + nuevoEstado);
            },
            error: function (xhr, status, err) {
                console.error("Error al cambiar estado:", err);
            }
        });
    }

    $("#notificacionIcon").on("click", function () {
        $("#notificacionPanel").toggle();
    });


    $.connection.hub.start().done(function () {
        console.log("SignalR conectado");
        cargarNotificacionesPendientes();
    });

    function cargarNotificacionesPendientes() {

        $.ajax({
            type: "POST",
            url: window.location.pathname + "/GetNotificacionesPendientes",
            data: JSON.stringify({ idEmpleado: parseInt(idEmpleado) }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {

                var lista = [];
                try {
                    lista = JSON.parse(response.d);
                } catch (e) {
                    lista = response.d;
                }

                if (!Array.isArray(lista)) return;

                lista.forEach(function (item) {

                    var mensaje = `
                        <div class="noti-mensaje mb-2 p-2 border rounded" data-idpedido="${item.idPedido}">
                            <strong>Mesa: ${item.idMesa}</strong><br/>
                            Pedido: ${item.idPedido}<br/>
                            <button class="btn btn-sm btn-success btn-cambiar-estado" data-id="${item.idPedido}" data-mesa="${item.idMesa}">Recogido</button>
                        </div>`;

                    $("#noti-list").prepend(mensaje);
                    contadorPedidos++;
                });

                actualizarContador();
            }
        });
    }

    actualizarContador();

});
