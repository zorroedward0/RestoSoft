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
        public int idUsuario = 0;
        public string nombreUsuarioQ = "";
        public string apellidoUsuarioQ = "";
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

            if (Session["UsuarioLogueado"] != null)
            {

                idUsuario = (int)HttpContext.Current.Session["idUsuario"];
                nombreUsuarioQ = HttpContext.Current.Session["nombre"].ToString();
                apellidoUsuarioQ = HttpContext.Current.Session["apellido"].ToString();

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

        protected void btnReserva_Click(object sender, EventArgs e)
        {
            if (idUsuario == 0 || nombreUsuarioQ == "" || apellidoUsuarioQ == "")
            {
                string scriptLogin = @"
Swal.fire({
    title: 'Inicia sesión',
    text: 'Debes iniciar sesión para hacer una reserva.',
    icon: 'warning',
    confirmButtonText: 'Ir al login',
    didOpen: (popup) => {
        popup.style.borderStyle = 'solid';
        popup.style.borderColor = '#000000';
        popup.style.borderWidth = '3px';
        popup.style.borderRadius = '50px';
        popup.style.boxShadow = '0 0 15px rgba(0,0,0,0.3)';
    }
}).then(() => {
    var Login = new bootstrap.Modal(document.getElementById('Login'));
    Login.show();
});";

                ScriptManager.RegisterStartupScript(this, GetType(), "abrirLoginModal", scriptLogin, true);
            }
            else
            {
                Response.Redirect("ReservacionMesas.aspx?idUsuario=" + idUsuario + "&nombreUsuario=" + nombreUsuarioQ + "&apellidoUsuario=" + apellidoUsuarioQ);
            }

        }
    }
    }