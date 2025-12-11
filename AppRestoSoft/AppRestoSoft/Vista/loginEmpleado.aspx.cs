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



            string redirectUrl = "AdminPage.aspx";

            string script = @"Swal.fire({icon: 'success',title: 'Felicidades',text: 'Se ha iniciado sesión correctamente',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
            ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);



        }



        protected void btnSesion_Click(object sender, EventArgs e)
        {

            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }




    }
}