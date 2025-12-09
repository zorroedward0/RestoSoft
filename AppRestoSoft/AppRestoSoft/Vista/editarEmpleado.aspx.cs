using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using asistenciaN.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class editarEmpleado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEmpleados();
            }


        }

        private void CargarEmpleados()
        {
            ClEmpleadoL objEmpleadoL = new ClEmpleadoL();
            List<ClEmpleado> listaEmpleado = objEmpleadoL.MtListarEmpleadoL(new ClEmpleado());

            rptEmpleado.DataSource = listaEmpleado;
            rptEmpleado.DataBind();
        }
        protected void btnEditarEmpleado_Click(object sender, EventArgs e)
        {
            int id = 0;
            int.TryParse(hfIdEmpleado.Value, out id);

            string nombre = txtNombre.Text ?? string.Empty;
            string apellido = txtApellido.Text ?? string.Empty;
            string documanto = txtDocumento.Text ?? string.Empty;
            string telefono = txtTelefono.Text ?? string.Empty;
            string email = txtEmail.Text ?? string.Empty;

            int estado = 0;
            int.TryParse(txtEstado.Text, out estado);

            string fotUrl = hfFoto.Value ?? string.Empty;

            if (fuFoto.HasFile)
            {
                var file = fuFoto.PostedFile;
                string fileName = System.IO.Path.GetFileName(file.FileName);

                string folderPath = Server.MapPath("\\Vista\\uploads_Empleado\\");
                if (!System.IO.Directory.Exists(folderPath))
                    System.IO.Directory.CreateDirectory(folderPath);


                string savePath = System.IO.Path.Combine(folderPath, fileName);



                int tam = fuFoto.PostedFile.ContentLength;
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
                    fotUrl = "\\Vista\\uploads_Empleado\\" + fileName;
                }


            }

            ClEmpleado empleado = new ClEmpleado();


            empleado.idEmpleado = id;
            empleado.nombre = nombre;
            empleado.apellido = apellido;
            empleado.documento = documanto;
            empleado.telefono = telefono;
            empleado.email = email;
            empleado.estado = estado;
            empleado.foto = fotUrl;


            Session["empleadoEditar"] = empleado;

            ClEmpleadoL objEmpleadoD = new ClEmpleadoL();
            objEmpleadoD.MtEditarEmpleadoL(empleado);


            CargarEmpleados();
        }
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = 0;
            int.TryParse(hdIdEliminarE.Value, out id);

            ClEmpleado empleado = new ClEmpleado();


            empleado.idEmpleado = id;

            ClEmpleadoL objEmpleadoD = new ClEmpleadoL();
            objEmpleadoD.MtEliminarEmpleadoL(empleado);


            CargarEmpleados();


        }
    }
}


   

    