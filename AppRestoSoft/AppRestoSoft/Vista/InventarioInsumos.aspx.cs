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

        /* ============================================================
         *                 BOTÓN CONFIRMAR ENTRADA
         * ============================================================ */
        protected void btnConfirmarEntrada_Click(object sender, EventArgs e)
        {
            int idInsumo = 0;
            int.TryParse(hfIdInsumoEntrada.Value, out idInsumo);

            int cantidad = 0;
            int.TryParse(txtCantidadEntrada.Text, out cantidad);

            int proveedor = Convert.ToInt32(txtProveedorEntrada.Text ?? string.Empty);

            if (idInsumo == 0 || cantidad <= 0)
            {
                return;
            }

            ClInsumo mov = new ClInsumo();
            mov.idInsumo = idInsumo;
            mov.cantidadActual = cantidad;
            mov.idProovedor = proveedor;

            ClInsumoL obj = new ClInsumoL();
            obj.MtRegistrarInsumoL(mov);

            CargarInsumos();
        }


        /* ============================================================
         *                 BOTÓN CONFIRMAR SALIDA
         * ============================================================ */
        protected void btnConfirmarSalida_Click(object sender, EventArgs e)
        {
            int idInsumo = 0;
            int.TryParse(hfIdInsumoSalida.Value, out idInsumo);

            int cantidad = 0;
            int.TryParse(txtCantidadSalida.Text, out cantidad);

            if (idInsumo == 0 || cantidad <= 0)
            {
                return;
            }

            ClInsumo mov = new ClInsumo();
            mov.idInsumo = idInsumo;
            mov.cantidadActual = cantidad;

            ClInsumoL obj = new ClInsumoL();
            obj.MtEditarInsumoL(mov);

            CargarInsumos();
        }


        /* ============================================================
         *                 BOTÓN CONFIRMAR AJUSTE
         * ============================================================ */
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
