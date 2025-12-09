using AppRestoSoft.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class CambioContraseña : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            HiddenField1.Value= Request.QueryString["idUsuario"];
        }
        protected void btnCambiar_Click(object sender, EventArgs e)
        {
            int idCliente = int.Parse(HiddenField1.Value);

            ClClienteD clienteD = new ClClienteD();
            bool resultado = clienteD.MtCambiarContraseña(idCliente, txtActual.Text, txtNueva.Text);

            if (resultado)
            {
                string redirectUrl ="Principal.aspx";

                string script = @"Swal.fire({icon: 'succes',title: 'Exito',text: 'Contraseña actualizada correctamente',confirmButtonText: 'Aceptar',confirmButtonColor: '#000000'}).then((result) => {if (result.isConfirmed) {
                window.location.href = '" + redirectUrl + @"';
            }
        });
    ";
                ClientScript.RegisterStartupScript(this.GetType(), "Upss", script, true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "error",
                    "Swal.fire('Error', 'La contraseña actual es incorrecta', 'error');",
                    true
                );
            }
        }

    }
}