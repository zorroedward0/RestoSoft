let carrito = [];
function obtenerCarrito() {
    return carrito;
}

function guardarCarrito(nuevoCarrito) {
    carrito = nuevoCarrito;
}

function agregarAlCarrito(btn) {
    const id = btn.getAttribute("data-id");
    const nombre = btn.getAttribute("data-nombre");
    const precio = parseFloat(btn.getAttribute("data-precio"));
    const imagen = btn.getAttribute("data-imagen");

    let carrito = obtenerCarrito();
    let existente = carrito.find(p => p.id === id);

    if (existente) {
        existente.cantidad += 1;
    } else {
        carrito.push({ id, nombre, precio, imagen, cantidad: 1 });
    }

    guardarCarrito(carrito);
    actualizarContador();
    mostrarCarrito();
}

let totalCarritoGlobal = 0;

function mostrarCarrito() {
    const carrito = obtenerCarrito();
    let html = "";

    if (carrito.length === 0) {
        totalCarritoGlobal = 0;
        document.getElementById("totalCarrito").textContent = "0.00";
        document.getElementById("valorTotalCarrito").value = "0.00";
        html = "<p class='text-center'>El carrito está vacío.</p>";
    } else {
        html += `
        <table class="table table-dark table-striped">
            <thead>
                <tr>
                    <th>Imagen</th>
                    <th>Curso</th>
                    <th>Precio</th>
                    <th>Cantidad</th>
                    <th>Subtotal</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody>
        `;

        let total = 0;

        carrito.forEach(p => {
            const subtotal = p.precio * p.cantidad;
            total += subtotal;

            html += `
                <tr>
                    <td><img src="${p.imagen}" width="60" /></td>
                    <td>${p.nombre}</td>
                    <td>$${p.precio.toFixed(2)}</td>

                    <td>
                        <button class="btn btn-sm btn-outline-light" onclick="cambiarCantidad('${p.id}', -1)">-</button>

                        <span class="mx-2">${p.cantidad}</span>

                        <button class="btn btn-sm btn-outline-light" onclick="cambiarCantidad('${p.id}', 1)">+</button>

                       
                        <input type="hidden" name="id_${p.id}" value="${p.id}">
                        <input type="hidden" name="nombre_${p.id}" value="${p.nombre}">
                        <input type="hidden" name="precio_${p.id}" value="${p.precio}">
                        <input type="hidden" name="cantidad_${p.id}" value="${p.cantidad}">
                        <input type="hidden" name="subtotal_${p.id}" value="${subtotal}">
                        <input type="hidden" name="imagen_${p.id}" value="${p.imagen}">
                    </td>

                    <td>$${subtotal.toFixed(2)}</td>

                    <td>
                        <button class="btn btn-sm btn-danger" onclick="eliminarDelCarrito('${p.id}')">X</button>
                    </td>
                </tr>
            `;
        });

        html += "</tbody></table>";

        totalCarritoGlobal = total;
        document.getElementById("totalCarrito").textContent = total.toFixed(2);
        document.getElementById("valorTotalCarrito").value = total.toFixed(2);
    }

    document.getElementById("listaCarrito").innerHTML = html;
}



function cambiarCantidad(id, delta) {
    let carrito = obtenerCarrito();
    let producto = carrito.find(p => p.id === id);
    if (!producto) return;

    producto.cantidad += delta;

    if (producto.cantidad <= 0) {
        carrito = carrito.filter(p => p.id !== id);
    }

    guardarCarrito(carrito);
    actualizarContador();
    mostrarCarrito();


    const inputCantidad = document.querySelector(`input[name="cantidad_${id}"]`);
    if (inputCantidad) {
        inputCantidad.value = producto.cantidad;
    }
}

function eliminarDelCarrito(id) {
    let carrito = obtenerCarrito().filter(p => p.id !== id);
    guardarCarrito(carrito);
    actualizarContador();
    mostrarCarrito();
}

function actualizarContador() {
    const carrito = obtenerCarrito();
    const total = carrito.reduce((sum, p) => sum + p.cantidad, 0);
    document.getElementById("contadorCarrito").textContent = total;
}


document.addEventListener("DOMContentLoaded", () => {
    actualizarContador();
    mostrarCarrito();
});
function abrirCarrito() {
    const modal = new bootstrap.Modal(document.getElementById('modalCarrito'));
    mostrarCarrito();
    modal.show();
}



console.log(totalCarritoGlobal)

document.getElementById("valorTotalCarrito").value = totalCarritoGlobal;