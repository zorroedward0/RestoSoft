using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class EstadoMesa : System.Web.UI.Page
    {
        private int numeroMesa;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                if (Request.QueryString["mesa"] != null)
                {
                    hfNumeroMesa.Value = Request.QueryString["mesa"];
                }
            }

        }

        protected void Click_btnDisponible (object sender, EventArgs e)
        {
            int numeroMesa = int.Parse(hfNumeroMesa.Value);
            ClMesasD oMesas = new ClMesasD();
            ClMesa oEstado = new ClMesa();

            oEstado.numeroMesa = numeroMesa;
            oEstado.estado = 1;

            oMesas.MtEstadoMesas(oEstado);
        }

    }
}