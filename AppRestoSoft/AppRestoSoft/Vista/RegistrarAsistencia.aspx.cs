using AppRestoSoft.Logica; // 👈 NECESARIO para usar ClAsistenciaLogica
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class RegistrarAsistencia : System.Web.UI.Page
    {
        
        private ClAsistenciaLogica logica = new ClAsistenciaLogica();

        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                lblMensaje.Text = "";
            }
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            
            if (int.TryParse(txtIdEmpleado.Text, out int idEmpleado))
            {
                
                lblMensaje.Text = "";

                
                string mensaje = logica.ProcesarMarcaje(idEmpleado, DateTime.Now);

                
                lblMensaje.Text = mensaje;

               
                if (mensaje.StartsWith("✅"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                }
                else if (mensaje.StartsWith("❌") || mensaje.StartsWith("Error"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }
                else if (mensaje.StartsWith("⚠"))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Orange;
                }
                else
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Blue;
                }

                
                txtIdEmpleado.Text = string.Empty;
            }
            else
            {
                
                lblMensaje.Text = "❌ Por favor, ingrese un número de identificación de empleado válido.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}