function abrirModalCrear(btn) {


    document.getElementById(txtNombrePlatoCId).value = "";
    document.getElementById(txtDescripcionCId).value = "";
    document.getElementById(txtPrecioCId).value = "";


    document.getElementById(ddlEspecialCId).value = false;
    document.getElementById(ddlDisponibleCId).value = true;


    var imgPreview = document.getElementById(imgPreviewCId);
    imgPreview.src = "/img/default.png";




    var modal = new bootstrap.Modal(document.getElementById("modalCrear"));
    modal.show();


}


$(document).ready(function () {
    $('#tblPlatos').DataTable({
        "pageLength": 15,
        "lengthChange": false,
        "info": true,
        "autoWidth": false
    });
});

function abrirModalEditar(btn) {
    var id = btn.getAttribute("data-id");
    var nombre = btn.getAttribute("data-nombre");
    var descripcion = btn.getAttribute("data-descripcion");
    var precio = btn.getAttribute("data-precio");
    var imagen = btn.getAttribute("data-imagen");
    var especial = btn.getAttribute("data-especial");
    var disponible = btn.getAttribute("data-disponible");
    var idPlatoCategoria = btn.getAttribute("data-idPlatoCategoria");
    var platoCategoria = btn.getAttribute("data-platoCategoria");

    document.getElementById(txtIdPlatoId).value = id;
    document.getElementById(txtNombrePlatoId).value = nombre;
    document.getElementById(txtDescripcionId).value = descripcion;
    document.getElementById(txtPrecioId).value = precio;
    document.getElementById("ddlCategoria").value = (idPlatoCategoria);


    document.getElementById(ddlEspecialId).value = (especial === "True" || especial === "true") ? "true" : "false";
    document.getElementById(ddlDisponibleId).value = (disponible === "True" || disponible === "true") ? "true" : "false";



    var imgPreview = document.getElementById(imgPreviewId);
    imgPreview.src = (imagen && imagen.trim() !== "") ? imagen : "/img/default.png";
    document.getElementById(hfImagenId).value = imagen || "";


    document.getElementById(hfIdPlatoId).value = id || "";




    var modal = new bootstrap.Modal(document.getElementById("modalEditar"));
    modal.show();


    var prueba = precio;
    console.log(precio);




}



function cargarIdEliminar(btn) {

    var id = btn.getAttribute("data-id");
    var nombre = btn.getAttribute("data-nombre");
    var imagen = btn.getAttribute("data-imagen");

    document.getElementById(hdIdEliminarId).value = id;
    document.getElementById(txtNombreEliminarId).value = nombre;
    var imgPreview = document.getElementById(imgEliminarId);
    imgPreview.src = imagen && imagen.trim() !== "" ? imagen : "/img/default.png";

    document.getElementById(hdIdEliminarEId).value = id || "";


    var modal = new bootstrap.Modal(document.getElementById("modalEliminar"));
    modal.show();

}





