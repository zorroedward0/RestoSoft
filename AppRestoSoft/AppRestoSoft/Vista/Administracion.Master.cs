using asistenciaN.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class Administracion : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            //imgUser.ImageUrl = HttpContext.Current.Session["imagenE"].ToString();
            //lblNameUser.Text = HttpContext.Current.Session["nombreE"].ToString();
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
            Response.Redirect("loginEmpleado.aspx");
        }

    }
}