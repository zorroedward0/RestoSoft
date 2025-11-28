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
    public partial class PedidosMesas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarMesas();

            }
        }

        protected void estadoMesas(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                ClMesa mesa = (ClMesa)e.Item.DataItem;

                Button btnEstado = (Button)e.Item.FindControl("btnEstado");
                Label lblEstado = (Label)e.Item.FindControl("lblEstado");

                if (mesa.estado == 1)
                {
                    lblEstado.Text = "DISPONIBLE";
                    btnEstado.Text = "Seleccionar";
                    btnEstado.Enabled = true;
                    lblEstado.CssClass = "EstadoDisponible";
                }
                else
                {
                    lblEstado.Text = "NO DISPONIBLE";
                    btnEstado.Text = "Ocupado";
                    btnEstado.Enabled = false;
                    lblEstado.CssClass = "EstadoNoDisponible";
                }
            }
        }


        protected void cargarMesas()
        {
            ClMesasD oMesas = new ClMesasD();
            List<ClMesa> listaMesas = oMesas.MtCargarMesas();
            RptMesas.DataSource = listaMesas;
            RptMesas.DataBind();
        }
        protected void Click_btnEstado(object sender, EventArgs e)
        {
            Button btnSeleccinar = (Button)sender;

            ClMesasD oMesas = new ClMesasD();
            ClMesa oEstado = new ClMesa();

            int numeroMesa = int.Parse(btnSeleccinar.CommandArgument);
            oEstado.numeroMesa = numeroMesa;
            oEstado.estado = 0;

            oMesas.MtEstadoMesas(oEstado);
            Response.Redirect("PedidoPlatos.aspx?mesa=" + numeroMesa);
            cargarMesas();
        }

        protected void btnExtra_Click(object sender, EventArgs e)
        {
            Button btnEstado = (Button)sender;
            int numeroMesa = int.Parse(btnEstado.CommandArgument);
            Response.Redirect("OpcionesMesas.aspx?mesa=" + numeroMesa); 
        }
    }
}