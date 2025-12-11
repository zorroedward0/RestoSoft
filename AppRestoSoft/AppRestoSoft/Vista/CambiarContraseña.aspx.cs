using AppRestoSoft.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class CambiarContraseña : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["token"] == "")
                {
                    Response.Redirect("Principal.aspx");
                }
                string token = Request.QueryString["token"];
                ClRecuperacionD recup = new ClRecuperacionD();

                int idCliente = recup.ValidarToken(token);
                hfIcliente.Value = idCliente.ToString();
                hfToken.Value = token.ToString();

                if (idCliente <= 0)
                {
                    lblMensaje.Text = "El enlace no es válido o ya expiró.";
                    panelCambio.Visible = false;
                  

                }
                else
                {
                    ViewState["idCliente"] = idCliente;
                    ViewState["token"] = token;
                    panelCambio.Visible = true;
                    lblMensaje.Visible = false;
                }
               
            }

        }

        protected void btnCambiar_Click(object sender, EventArgs e)
        {
            string n1 = txtContraseñaN.Text;
            string n2 = txtConfirmacion.Text;

            if (n1 != n2)
            {
                lblMensaje.Visible = true;
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }
            if (n1 == n2)
            {
                lblMensaje.Visible = false;
            }
            

            int idCliente = Convert.ToInt32(hfIcliente.Value);
            int idclienter = idCliente;
            ClRecuperacionD recup = new ClRecuperacionD();

            int resultado = recup.CambiarContraseña(idCliente, n1);
            if (resultado==1)
            {
                string redirectUrl = "Principal.aspx";

                string script = @"Swal.fire({icon: 'success',title: 'Muy bien',text: 'La contraseña se cambió correctamente.',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);
                panelCambio.Visible = false;
            }
            else if (resultado==0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Upss",
       "Swal.fire({ icon: 'error', title: 'Upss', text: 'Error al cambiar contraseña', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
                Response.Redirect(Request.RawUrl);
            }
        }
    }
}
