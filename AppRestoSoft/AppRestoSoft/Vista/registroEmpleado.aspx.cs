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
    public partial class registroEmpleado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                cargarRol();


            }



        }
        private void cargarRol()
        {

            ClEmpleadoL objEmpleadoL = new ClEmpleadoL();
            List<ClRol> Roles = objEmpleadoL.MtListarRol();

            ddlRol.DataSource = Roles;
            ddlRol.DataTextField = "nombreRol";
            ddlRol.DataValueField = "idRol";
            ddlRol.DataBind();

            ddlRol.Items.Insert(0, new ListItem("-- Seleccione un rol --", ""));

            if (!Roles.Any())
            {
                lblMensaje.Text = "Error al cargar roles: ";
                lblMensaje.CssClass = "alert alert-danger";

            }



        }
        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtDocumento.Text = "";
            txtTelefono.Text = "";
            txtEmail.Text = "";
            txtContraseñaRegi.Text = "";
            ddlEstado.SelectedIndex = 0;
            ddlRol.SelectedIndex = 0;

        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            int rolE = Convert.ToInt32(ddlRol.SelectedValue);
            string contraseña = txtContraseñaRegi.Text;

            ClEmpleado nuevoEmpleado = new ClEmpleado();





            if (ddlRol.SelectedIndex == 0)
            {
                lblMensaje.Text = "Debe seleccionar un rol.";
                lblMensaje.CssClass = "alert alert-danger";
                return;
            }

            string imagenUrl = "/img/empleados/default.png";

            if (fuFoto.HasFile)
            {
                var file = fuFoto.PostedFile;
                string fileName = System.IO.Path.GetFileName(file.FileName);
                string savePath = Server.MapPath("uploads/" + fileName);

                int tam = fuFoto.PostedFile.ContentLength;
                int limite = 10485760;

                if (tam > limite)
                {
                    lblMensaje.Text = "La imagen no puede superar los 10MB.";
                    lblMensaje.CssClass = "alert alert-warning";
                    return;
                }
                else
                {
                    file.SaveAs(savePath);
                    imagenUrl = "uploads/" + fileName;
                }
            }
            nuevoEmpleado.nombre = txtNombre.Text.Trim();
            nuevoEmpleado.apellido = txtApellido.Text.Trim();
            nuevoEmpleado.documento = txtDocumento.Text.Trim();
            nuevoEmpleado.telefono = txtTelefono.Text.Trim();
            nuevoEmpleado.email = txtEmail.Text.Trim();
            nuevoEmpleado.contraseña = contraseña;
            nuevoEmpleado.estado = Convert.ToInt32(ddlEstado.SelectedValue);
            nuevoEmpleado.foto = imagenUrl;
            nuevoEmpleado.idRol = rolE;

            ClEmpleadoL objEmpleadoL = new ClEmpleadoL();
            bool registrado = objEmpleadoL.MtRegistro(nuevoEmpleado);



            if (registrado)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Registrado",
                "Swal.fire({ icon: 'success', title: 'Registrado', text: 'Se ha Registrado Correctamente, Bienvenido....', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
                LimpiarCampos();
            }
            else
            {
                lblMensaje.Text = "Error al registrar el empleado.";
                lblMensaje.CssClass = "alert alert-danger";
            }




        }


    }
}