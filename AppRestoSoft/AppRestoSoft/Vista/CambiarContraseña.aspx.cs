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
                string token = Request.QueryString["token"];
                ClRecuperacionD recup = new ClRecuperacionD();

                int idCliente = recup.ValidarToken(token);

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
                }
            }
        }

        protected void btnCambiar_Click(object sender, EventArgs e)
        {
            string n1 = txtNueva1.Text;
            string n2 = txtConfirmacion.Text;

            if (n1 != n2)
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }

            int idCliente = (int)ViewState["idCliente"];
            ClRecuperacionD recup = new ClRecuperacionD();

            if (recup.CambiarContrasena(idCliente, n1))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Muy bien",
       "Swal.fire({ icon: 'succes', title: 'Muy bien', text: 'La contraseña se cambió correctamente.', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
                panelCambio.Visible = false;
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Upss",
       "Swal.fire({ icon: 'error', title: 'Upss', text: 'Error al cambiar contraseña', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }
        }
    }
}
