using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class MenuPlatos : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarPlatos();
                ClPlatoCategoriaD objPlatoC = new ClPlatoCategoriaD();
                var listaDeDatos = objPlatoC.MtListarPlatoCategoria();
                ddlCategoria.DataSource = listaDeDatos;
                ddlCategoria.DataTextField = "platoCategoria";
                ddlCategoria.DataValueField = "idPlatoCategoria";
                ddlCategoria.DataBind();

                ddlCategoriaC.DataSource = listaDeDatos;
                ddlCategoriaC.DataTextField = "platoCategoria";
                ddlCategoriaC.DataValueField = "idPlatoCategoria";
                ddlCategoriaC.DataBind();
            }
        }

        private void CargarPlatos()
        {
            ClPlatoL objPlatoD = new ClPlatoL();
            List<ClPlato> listaCursos = objPlatoD.MtListarPlatoL();

            rptPlatos.DataSource = listaCursos;
            rptPlatos.DataBind();
        }

        protected void btnEditarPlato_Click(object sender, EventArgs e)
        {
            int id = 0;
            int.TryParse(hfIdPlato.Value, out id);

            string nombre = txtNombrePlato.Text ?? string.Empty;
            string descripcion = txtDescripcion.Text ?? string.Empty;

            int precio = 0;
            int.TryParse(txtPrecio.Text, out precio);

            bool especial = false;
            bool.TryParse(ddlEspecial.SelectedValue, out especial);

            bool disponible = false;
            bool.TryParse(ddlDisponible.SelectedValue, out disponible);

            int idCategoria = Convert.ToInt32(ddlCategoria.SelectedValue);

            string imagenUrl = hfImagen.Value ?? string.Empty;

            if (fuImagenNueva.HasFile)
            {
                var file = fuImagenNueva.PostedFile;
                string fileName = System.IO.Path.GetFileName(file.FileName);
                string savePath = Server.MapPath("uploads/" + fileName);

                int tam = fuImagenNueva.PostedFile.ContentLength;
                int limite = 5000000;

                if (tam > limite)
                {


                    ScriptManager.RegisterStartupScript(
                     this,
                     this.GetType(),
                     "SwalWarning",
                     "Swal.fire({icon:'warning', title:'Formato incorrecto', text:'La imagen no puede superar los 5 mb', showCancelButton:true, confirmButtonText:'Sí, continuar', cancelButtonText:'Cancelar'});",
                     true
                 );
                    return;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(
this,
this.GetType(),
"SwalSuccess",
"Swal.fire({icon:'success', title:'Operación exitosa', text:'Los datos se guardaron correctamente', confirmButtonText:'Aceptar'});",
true
);
                    file.SaveAs(savePath);
                    imagenUrl = "uploads/" + fileName;
                }


            }

            ClPlato plato = new ClPlato();


            plato.idPlato = id;
            plato.nombrePlato = nombre;
            plato.descripcion = descripcion;
            plato.precio = precio;
            plato.especial = especial;
            plato.disponible = disponible;
            plato.imagen = imagenUrl;
            plato.idPlatoCategoria = idCategoria;


            Session["platoEditar"] = plato;

            ClPlatoL objPlatoD = new ClPlatoL();
            objPlatoD.MtEditarPlatoL(plato);


            CargarPlatos();
        }


        protected void recargar_button_Click(object sender, EventArgs e)
        {
            Response.Redirect("Platos2.aspx");
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = 0;
            int.TryParse(hdIdEliminarE.Value, out id);

            ClPlato plato = new ClPlato();


            plato.idPlato = id;

            ClPlatoL objPlatoD = new ClPlatoL();
            objPlatoD.MtEliminarPlatoL(plato);


            CargarPlatos();

        }

        protected void btnCrearPlato_Click(object sender, EventArgs e)
        {


            string nombre = txtNombrePlatoC.Text ?? string.Empty;
            string descripcion = txtDescripcionC.Text ?? string.Empty;

            int precio = 0;
            int.TryParse(txtPrecioC.Text, out precio);

            bool especial = false;
            bool.TryParse(ddlEspecialC.Text, out especial);

            bool disponible = false;
            bool.TryParse(ddlDisponibleC.Text, out disponible);
            int idCategoria = Convert.ToInt32(ddlCategoriaC.SelectedValue);
            string imagenUrl = imgPreviewC.ImageUrl ?? string.Empty;

            if (fuImagenNuevaC.HasFile)
            {
                var file = fuImagenNuevaC.PostedFile;
                string fileName = System.IO.Path.GetFileName(file.FileName);
                string savePath = Server.MapPath("uploads/" + fileName);

                int tam = fuImagenNuevaC.PostedFile.ContentLength;
                int limite = 5000000;

                if (tam > limite)
                {


                    ScriptManager.RegisterStartupScript(
                     this,
                     this.GetType(),
                     "SwalWarning",
                     "Swal.fire({icon:'warning', title:'Formato incorrecto', text:'La imagen no puede superar los 5 mb', showCancelButton:true, confirmButtonText:'Sí, continuar', cancelButtonText:'Cancelar'});",
                     true
                 );
                    return;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(
this,
this.GetType(),
"SwalSuccess",
"Swal.fire({icon:'success', title:'Operación exitosa', text:'Los datos se guardaron correctamente', confirmButtonText:'Aceptar'});",
true
);
                    file.SaveAs(savePath);
                    imagenUrl = "uploads/" + fileName;
                }


            }

            ClPlato plato = new ClPlato();


            plato.nombrePlato = nombre;
            plato.descripcion = descripcion;
            plato.precio = precio;
            plato.especial = especial;
            plato.disponible = disponible;
            plato.imagen = imagenUrl;
            plato.idPlatoCategoria = idCategoria;



            ClPlatoL objPlatoD = new ClPlatoL();
            objPlatoD.MtRegitrarPlatoL(plato);


            CargarPlatos();
        }

        protected void lkVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminPage.aspx");
        }
    }

}

