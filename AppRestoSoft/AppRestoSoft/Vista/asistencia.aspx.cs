using asistenciaN.Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace asistenciaN.Vista
{
    public partial class asistencia : System.Web.UI.Page
    {
        ClAsistenciaL logica = new ClAsistenciaL();
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnEntrada_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = logica.RegistrarEntrada(txtDocumento.Text.Trim());
        }

        protected void btnSalida_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = logica.RegistrarSalida(txtDocumento.Text.Trim());
        }
    }
}