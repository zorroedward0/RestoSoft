using AppRestoSoft.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class OlvidoContraseña : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            if (txtCorreo.Text == "")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Execelente",
"Swal.fire({ icon: 'error', title: 'Upss', text: 'Rellene todos los campos ', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }
            else
            {
                string correo = txtCorreo.Text.Trim();


                ClRecuperacionD recup = new ClRecuperacionD();
                bool enviado = recup.GenerarToken(correo, Request.Url.GetLeftPart(UriPartial.Authority));

                if (enviado)
                {
                    string redirectUrl = "Principal.aspx";

                    string script = @"Swal.fire({icon: 'success',title: 'Completado',text: 'Se envió un enlace para restablecer la contraseña',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                    ClientScript.RegisterStartupScript(this.GetType(), "Felicidades", script, true);
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "Execelente",
    "Swal.fire({ icon: 'error', title: 'Upss', text: '¡Correo electronico no encontrado!', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
                }

            }


        }
    }
}