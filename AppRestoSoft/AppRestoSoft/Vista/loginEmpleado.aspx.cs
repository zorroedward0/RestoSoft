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

            
            //ScriptManager.RegisterStartupScript(this, GetType(), "ShowLogin",
            //    "var m = new bootstrap.Modal(document.getElementById('login')); m.show();", true);
            //if (registrado)
            //{
            //    ClientScript.RegisterStartupScript(this.GetType(), "Registrado",
            //    "Swal.fire({ icon: 'success', title: 'Registrado', text: 'Se ha Registrado Correctamente, Bienvenido....', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            //    LimpiarCampos();
            

        }

        protected void btnSesion_Click(object sender, EventArgs e)
        {
            
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }




    }
}