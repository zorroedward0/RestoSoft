using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using asistenciaN.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class RegisEmpleado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }





        protected void btnIngreso(object sender, EventArgs e)
        {

            string empleado = txtUsuario.Text;
            string contraseña = txtContraseñaLogin.Text;

            ClEmpleadoL oEmpleadoL = new ClEmpleadoL();

            bool login = oEmpleadoL.MtLogin(empleado, contraseña);

            if (login)
            {
                int idRol = Convert.ToInt32(Session["idRolE"]);

                if (idRol == 1)
                {

                    string redirectUrl = "AdminPage.aspx";

                    string script = @"Swal.fire({icon: 'success',title: 'Felicidades',text: 'Se ha iniciado Sesion Correctamente',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                    ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);


                }
                if (idRol == 2)
                {
                    string redirectUrl = "MeseroPage.aspx";

                    string script = @"Swal.fire({icon: 'success',title: 'Felicidades',text: 'Se ha iniciado Sesion Correctamente',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                    ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);
                }
                if (idRol == 3)
                {
                    string redirectUrl = "CocineroPage.aspx";

                    string script = @"Swal.fire({icon: 'success',title: 'Felicidades',text: 'Se ha iniciado Sesion Correctamente',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                    ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);
                }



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
                ClientScript.RegisterStartupScript(this.GetType(), "Datos incorrectos", script, true);

            }






        }



        protected void btnSesion_Click(object sender, EventArgs e)
        {

            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }




    }
}