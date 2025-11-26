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
    public partial class Principal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (Session["UsuarioLogueado"] != null)
                {

                }
                else
                {
                    btnSesion.Visible = false;
                }

                CargarPlatos();
            }
        }



        private void CargarPlatos()
        {
            ClPlatoL objPlatoL = new ClPlatoL();
            List<ClPlato> listaCursos = objPlatoL.MtListarPlatoEspecialL();

            rptPlatos.DataSource = listaCursos;
            rptPlatos.DataBind();
        }



        protected void btnIngreso(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;

            ClClienteL oDatoUsuarioL = new ClClienteL();

            bool login = oDatoUsuarioL.MtLogin(usuario, contraseña);

            if (login)
            {
                btnLogin.Visible = false;
                btnRegister.Visible = false;
                btnSesion.Visible = true;
                lblMensaje.Text = "Bienvenido";
                string script = @"Swal.fire({
                icon: 'success',
                title: 'Sesión iniciada correctamente',
                showConfirmButton: false,
                timer: 1000
                }).then(() => {
                var modal = bootstrap.Modal.getInstance(document.getElementById('login'));
                if (modal) modal.hide();
});";
                ScriptManager.RegisterStartupScript(this, GetType(), "LoginExitoso", script, true);

            }
            else
            {
                lblMensaje.Text = "Contraseña Incorrecta";
                string script = @"Swal.fire({
                icon: 'error',
                title: 'Usuario o contraseña incorrectos',
                text: 'Usuario o Contraseña INCORRECTOS',
                confirmButtonText: 'Aceptar',
                confirmButtonColor: '#007BFF'
                }).then(() => {
                var modal = new bootstrap.Modal(document.getElementById('login'));
                modal.show();});";
                ScriptManager.RegisterStartupScript(this, GetType(), "LoginFallido", script, true);
            }
        }

        protected void btnRegistro_Click(object sender, EventArgs e)
        {
            Modelo.ClCliente NuevoRegistro = new Modelo.ClCliente();
            NuevoRegistro.nombre = txtNombre.Text;
            NuevoRegistro.apellido = txtApellido.Text;
            NuevoRegistro.telefono = txtTelefono.Text;
            NuevoRegistro.email = txtCorreo.Text;
            NuevoRegistro.contraseña = txtContraseñaR.Text;

            ClClienteD oUsuarioD = new ClClienteD();
            bool registrado = oUsuarioD.MtRegistro(NuevoRegistro);

            lblMensaje2.Text = "Registrado Satisfactoriamente";

            if (registrado)
            {

                ClientScript.RegisterStartupScript(this.GetType(), "Registrado",
                "Swal.fire({ icon: 'success', title: 'Registrado', text: 'Se ha Registrado Correctamente, Bienvenido....', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }
        }
        protected void btnSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            string script = @"Swal.fire({
                icon: 'success',
                title: 'Session Cerrada',
                showConfirmButton: false,
                timer: 1000
                }).then(() => {
                var modal = bootstrap.Modal.getInstance(document.getElementById('login'));
                if (modal) modal.hide();
                window.location.href = 'Principal.aspx'});";
            ScriptManager.RegisterStartupScript(this, GetType(), "Sesion Cerrada", script, true);


        }

        protected void pageAdmin_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminPage.aspx");
        }
    }
    }