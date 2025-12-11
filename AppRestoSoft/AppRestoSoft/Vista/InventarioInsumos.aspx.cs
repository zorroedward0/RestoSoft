using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using gestionInventario.Datos;
using gestionInventario.Logica;
using gestionInventario.Modelo;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace gestionInventario.Vista
{
    public partial class InventarioInsumos : System.Web.UI.Page
    {
        ClInsumoL oInsumoL = new ClInsumoL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarInsumos();

                DataTable dt = ObtenerProveedores();
                ddlProveedorEntrada.DataSource = dt;
                ddlProveedorEntrada.DataTextField = "nombre";
                ddlProveedorEntrada.DataValueField = "idProovedor";
                ddlProveedorEntrada.DataBind();
                ddlProveedorEntrada.Items.Insert(0, new ListItem("Seleccione un proveedor", ""));

                ddlInsumoEditar.DataSource = dt;
                ddlInsumoEditar.DataTextField = "nombre";
                ddlInsumoEditar.DataValueField = "idProovedor";
                ddlInsumoEditar.DataBind();
                ddlInsumoEditar.Items.Insert(0, new ListItem("Seleccione un proveedor", ""));
            }
        }

        private DataTable ObtenerProveedores()
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();

            string query = "SELECT idProovedor, nombre FROM proovedor";
            SqlDataAdapter da = new SqlDataAdapter(query, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            oConex.MtCerrarConexion();
            return dt;
        }

        public void cargarInsumos()
        {
            DataTable dt = oInsumoL.MtListarInsumos();
            rptInsumos.DataSource = dt;
            rptInsumos.DataBind();
        }

        protected void btnConfirmarEntrada_Click(object sender, EventArgs e)
        {
            ClInsumo obj = new ClInsumo();
            obj.nombre = txtNombreEntrada.Text;
            obj.unidadMedida = txtUnidadEntrada.Text;
            obj.cantidadActual = txtCantidadEntrada.Text;
            obj.idProovedor = Convert.ToInt32(ddlProveedorEntrada.SelectedValue);
            obj.estado = ddlEstado.SelectedValue == "true";

            bool ok = oInsumoL.MtEntrarInsumo(obj);

            if (ok)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Hecho",
       "Swal.fire({ icon: 'success', title: 'Hecho', text: 'Se ha registrado el insumo', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }

            cargarInsumos();
        }

        protected void btnConfirmarSalida_Click(object sender, EventArgs e)
        {
            int id = int.Parse(hfIdInsumoSalida.Value);
            bool eliminado = oInsumoL.MtSacarInsumo(id);
            if (eliminado)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "Hecho",
       "Swal.fire({ icon: 'success', title: 'Hecho', text: 'Se ha eliminado el insumo', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);
            }
        

            cargarInsumos();
        }

        protected void btnConfirmarAjuste_Click(object sender, EventArgs e)
        {
            int id = int.Parse(hfIdInsumoAjuste.Value);
            string nombre = txtNombreAjuste.Text;
            string unidad = txtUnidadAjuste.Text;
            string cantidad = txtNuevoStock.Text;
            bool estado = txtEstadoAjuste.SelectedValue == "true";
            int proveedor = Convert.ToInt32(ddlInsumoEditar.SelectedValue);

            string resp = oInsumoL.MtAjustarInsumo(id, nombre, unidad, cantidad, estado, proveedor);
            ClientScript.RegisterStartupScript(this.GetType(), "Completo",
                   "Swal.fire({ icon: 'success', title: 'Completo', text: '" + resp+"', confirmButtonText: 'Aceptar',confirmButtonColor: '#000000' });", true);

            cargarInsumos();
        }
    }
}