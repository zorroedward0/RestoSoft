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


                if (Session["swalLogin"] != null)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SwalLogin",
                        Session["swalLogin"].ToString(), true);
                    Session.Remove("swalLogin");
                }

                if (Session["swalLoginError"] != null)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SwalLoginError",
                        Session["swalLoginError"].ToString(), true);
                    Session.Remove("swalLoginError");
                }

                if (Session["swalCerrarSesion"] != null)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SwalCerrarSesion",
                        Session["swalCerrarSesion"].ToString(), true);
                    Session.Remove("swalCerrarSesion");
                    Session.Clear();
                    Session.Abandon();
                }

                if (Session["swalRegistro"] != null)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "SwalRegistro",
                        Session["swalRegistro"].ToString(), true);
                    Session.Remove("swalRegistro");
                }

                if (Session["UsuarioLogueado"] != null)
                {

                    btnLogin.Visible = false;
                    btnRegister.Visible = false;
                    btnSesion.Visible = true;
                    btnEditar.Visible = true;
                }
                else
                {
                    btnSesion.Visible = false;
                    btnEditar.Visible = false;
                }

                CargarPlatos();
            }
            RegistrarEnterParaModales(btnLogearse, btnRegistrar);
            if (Session["UsuarioLogueado"] != null)
            {
                idUsuario = (int)Session["idUsuario"];
                nombreUsuarioQ = Session["nombre"].ToString();
                apellidoUsuarioQ = Session["apellido"].ToString();
            }

        }
        private void RegistrarEnterParaModales(Button botonLogin, Button botonRegistrar)
        {
            string script = @"
     document.addEventListener('keypress', function(e) {

         if (e.key === 'Enter') {

        
             var modalLogin = document.getElementById('Login');
             var loginAbierto = modalLogin && modalLogin.classList.contains('show');

          
             var modalRegister = document.getElementById('Registrar');
             var registerAbierto = modalRegister && modalRegister.classList.contains('show');

             if (loginAbierto) {
                 document.getElementById('" + botonLogin.ClientID + @"').click();
             }

             if (registerAbierto) {
                 document.getElementById('" + botonRegistrar.ClientID + @"').click();
             }
         }
     });
 ";

            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "enterMultiModal",
                script,
                true
            );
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
                string script = @"
                    document.body.classList.remove('modal-open');
                    document.querySelectorAll('.modal-backdrop').forEach(e => e.remove());

                    Swal.fire({
                        icon: 'success',
                        title: 'Sesión iniciada',
                        text: 'Bienvenido nuevamente',
                        background: '#ffffff',
                        color: '#000000',
                        timer: 1800,
                        showConfirmButton: false,
                        customClass: { popup: 'swal2-rounded swal2-elevation' }
                    });
                ";

                Session["swalLogin"] = script;
                Response.Redirect("Principal.aspx");
            }
            else
            {
                string script = @"
                    Swal.fire({
                        icon: 'error',
                        title: 'Datos incorrectos',
                        text: 'El usuario o la contraseña no coinciden',
                        background: '#ffffff',
                        color: '#000000',
                        confirmButtonText: 'Intentar nuevamente',
                        confirmButtonColor: '#000000',
                        customClass: { popup: 'swal2-rounded swal2-elevation' }
                    }).then(() => {
                        var modal = new bootstrap.Modal(document.getElementById('login'));
                        modal.show();
                    });
                ";

                Session["swalLoginError"] = script;
                Response.Redirect("Principal.aspx");
            }
        }

        protected void btnRegistro_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNombre.Text) || !string.IsNullOrEmpty(txtApellido.Text) || !string.IsNullOrEmpty(txtTelefono.Text) || !string.IsNullOrEmpty(txtCorreo.Text) || !string.IsNullOrEmpty(txtContraseñaR.Text))
            {
                ClCliente NuevoRegistro = new Modelo.ClCliente();
                NuevoRegistro.nombre = txtNombre.Text;
                NuevoRegistro.apellido = txtApellido.Text;
                NuevoRegistro.telefono = txtTelefono.Text;
                NuevoRegistro.email = txtCorreo.Text;
                NuevoRegistro.contraseña = txtContraseñaR.Text;


                ClClienteD oUsuarioD = new ClClienteD();
                bool registrado = oUsuarioD.MtRegistro(NuevoRegistro);

                if (registrado)
                {
                    string script = @"
                    Swal.fire({
                        icon: 'success',
                        title: 'Registrado',
                        text: 'Se ha registrado correctamente. Bienvenido.',
                        background: '#ffffff',
                        color: '#000000',
                        timer: 1800,
                        showConfirmButton: false,
                        customClass: { popup: 'swal2-rounded swal2-elevation' }
                    });
                ";

                    Session["swalRegistro"] = script;
                    Response.Redirect("Principal.aspx");
                }
            }
            else if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtApellido.Text) || string.IsNullOrEmpty(txtTelefono.Text) || string.IsNullOrEmpty(txtCorreo.Text) || string.IsNullOrEmpty(txtContraseñaR.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Upss",
"Swal.fire({ icon: 'error', title: 'Upss', text: 'No dejes espacios vacios', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }


        }

        protected void btnSesion_Click(object sender, EventArgs e)
        {
            string script = @"
                Swal.fire({
                    icon: 'success',
                    title: 'Sesión cerrada',
                    background: '#ffffff',
                    color: '#000000',
                    timer: 1500,
                    showConfirmButton: false,
                    customClass: { popup: 'swal2-rounded swal2-elevation' }
                }).then(() => {
                    window.location.href = 'Principal.aspx?logout=1';
                });
            ";

            Session["swalCerrarSesion"] = script;
            Response.Redirect("Principal.aspx");
        }

        protected void pageAdmin_Click(object sender, EventArgs e)
        {
            Response.Redirect("loginEmpleado.aspx");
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
                    });
                ";

                ScriptManager.RegisterStartupScript(this, GetType(), "abrirLoginModal",
                    scriptLogin, true);
            }
            else
            {
                Response.Redirect(
                    "ReservacionMesas.aspx?idUsuario=" + idUsuario +
                    "&nombreUsuario=" + nombreUsuarioQ +
                    "&apellidoUsuario=" + apellidoUsuarioQ
                );
            }
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            Response.Redirect("CambioContraseña.aspx?idUsuario=" + idUsuario);
        }
    }
}
