using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class PedidoNuevo : System.Web.UI.Page
    {
        private static List<ClDetallePedido> listaTemporal = new List<ClDetallePedido>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarMesas();
                CargarPlatos();
                RefrescarGrilla();
            }
        }

        private void CargarMesas()
        {
            ClMesasD mesas = new ClMesasD();
            ddlMesa.DataSource = mesas.MtCargarMesas();
            ddlMesa.DataTextField = "numeroMesa";
            ddlMesa.DataValueField = "numeroMesa";
            ddlMesa.DataBind();
        }

        private void CargarPlatos()
        {
            ClPlatoD platos = new ClPlatoD();
            ddlPlato.DataSource = platos.MtListarPlatos();
            ddlPlato.DataTextField = "nombrePlato";
            ddlPlato.DataValueField = "idPlato";
            ddlPlato.DataBind();
        }

        private void RefrescarGrilla()
        {
            gvDetalle.DataSource = listaTemporal;
            gvDetalle.DataBind();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            listaTemporal.Add(new ClDetallePedido
            {
                idPlato = int.Parse(ddlPlato.SelectedValue),
                nombrePlato = ddlPlato.SelectedItem.Text,
                cantidad = int.Parse(txtCantidad.Text)
            });

            RefrescarGrilla();
            txtCantidad.Text = "";
        }

        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (listaTemporal.Count == 0)
                return;

            ClPedidoD pedidoD = new ClPedidoD();

            int idPedido = pedidoD.CrearPedido(
                int.Parse(ddlMesa.SelectedValue),
                txtObs.Text
            );

            foreach (var item in listaTemporal)
            {
                pedidoD.InsertarDetalle(idPedido, item.idPlato, item.cantidad);
            }

            ClMesasD mesas = new ClMesasD();
            mesas.MtEstadoMesas(new ClMesa
            {
                numeroMesa = int.Parse(ddlMesa.SelectedValue),
                estado = 1 
            });

            listaTemporal.Clear();
            RefrescarGrilla();
            txtCantidad.Text = "";
            txtObs.Text = "";

            Response.Redirect("~/Vista/pruebasbasPago/PlatoVistaCosina.aspx");
        }





    }
}
