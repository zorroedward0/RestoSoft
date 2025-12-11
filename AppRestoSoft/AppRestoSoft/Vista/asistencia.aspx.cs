using asistenciaN.Datos;
using asistenciaN.Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace asistenciaN.Vista
{
    public partial class asistencia : System.Web.UI.Page
    {
        ClAsistenciaL logica = new ClAsistenciaL();
        protected void Page_Load(object sender, EventArgs e)
        {

        }







        protected void btnAsistencia_Click(object sender, EventArgs e)
        {

            string documento = txtDocumento.Text.Trim();

            if (documento == "")
            {
                lblMensaje.Text = "Ingrese el documento";
                return;
            }

            ClAsistenciaD asistencia = new ClAsistenciaD();
            ClEmpleadoD empleadoD = new ClEmpleadoD();

            var empleado = empleadoD.ObtenerEmpleadoPorDocumento(documento);

            if (empleado == null)
            {
                lblMensaje.Text = "Empleado no encontrado";
                return;
            }


            int asistenciaHoy = asistencia.ObtenerAsistenciaHoy(documento);

            switch (asistenciaHoy)
            {
                case 0:

                    asistencia.RegistrarEntrada(documento);
                    lblMensaje.Text = "Usuario " + empleado.nombre + " registró su asistencia";
                    break;

                default:

                    bool salida = asistencia.RegistrarSalida(documento);

                    if (salida)
                        lblMensaje.Text = "Usuario " + empleado.nombre + " terminó su asistencia";
                    else
                        lblMensaje.Text = "Error al registrar salida";
                    break;
            }


        }
        protected void txtdocumento_TextChanged(object sender, EventArgs e)
        {
            string documento = txtDocumento.Text.Trim();



            if (string.IsNullOrEmpty(documento))
            {
                LimpiarLabels();
                return;
            }

            ClEmpleadoD empleadoD = new ClEmpleadoD();

            var empleado = empleadoD.ObtenerEmpleadoPorDocumento(documento);

            if (empleado != null)
            {
                lblMensaje.Text = "Bienvenid@!!!";
                lblNombre.Text = empleado.nombre;
                lblApellido.Text = empleado.apellido;
                lblDocumento.Text = empleado.documento;
                lblTelefono.Text = empleado.telefono;
                lblCorreo.Text = empleado.email;
                lblEstado.Text = empleado.estado.ToString();


                imgEmpleado.Visible = true;
                if (imgEmpleado.ImageUrl == "")
                {
                    imgEmpleado.ImageUrl = "platos/NoImagen.png";
                }
                imgEmpleado.ImageUrl = empleado.foto;



            }

            else
            {
                LimpiarLabels();
                lblMensaje.Text = "<span style='color:red;'>Empleado no encontrado</span>";
                imgEmpleado.Visible = false;
                lblMensaje.Text = "Empleado no encontrado";
            }

        }
        private void LimpiarLabels()
        {
            lblNombre.Text = "";
            lblApellido.Text = "";
            lblDocumento.Text = "";
            lblTelefono.Text = "";
            lblCorreo.Text = "";
            lblEstado.Text = "";
        }
    }
}