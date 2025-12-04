using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using gestionInventario.Logica;

namespace gestionInventario.Vista
{
    public partial class InventarioInsumos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarInsumos();
            }
            CargarInsumos();

        }

        private void CargarInsumos()
        {
            ClInsumoL objInsumoL = new ClInsumoL();
            List<ClInsumo> lista = objInsumoL.MtListarInsumosL();

            rptInsumos.DataSource = lista;
            rptInsumos.DataBind();
        }



        protected void btnConfirmarAjuste_Click(object sender, EventArgs e)
        {
            int idInsumo = 0;
            int.TryParse(hfIdInsumoAjuste.Value, out idInsumo);

            int nuevoStock = 0;
            int.TryParse(txtNuevoStock.Text, out nuevoStock);

            if (idInsumo == 0 || nuevoStock < 0)
            {
                return;
            }

            ClInsumo insumo = new ClInsumo();
            insumo.idInsumo = idInsumo;
            insumo.cantidadActual = nuevoStock;

            ClInsumoL obj = new ClInsumoL();
            obj.MtEditarInsumoL(insumo);

            CargarInsumos();

        }
    }
}
