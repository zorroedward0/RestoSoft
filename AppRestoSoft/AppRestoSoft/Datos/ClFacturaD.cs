using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClFacturaD
    {

        ClConexion oConex = new ClConexion();

        public int MtCrearFactura(DateTime fecha, decimal total, string metodoPago, string estado, int idPedido)
        {
            string consulta = "INSERT INTO factura (fecha, total, metodoPago, estado, idPedido)VALUES (@fecha, @total, @metodoPago, @estado, @idPedido); SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@fecha", fecha);
            cmd.Parameters.AddWithValue("@total", total);
            cmd.Parameters.AddWithValue("@metodoPago", metodoPago);
            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@idPedido", idPedido);

            int idFactura = Convert.ToInt32(cmd.ExecuteScalar());
            oConex.MtCerrarConexion();

            return idFactura;
        }


        public DataTable MtListarFactura(int idFactura)
        {
            string consulta = "SELECT f.idFactura, f.idPedido, f.fecha, f.total, f.metodoPago, f.estado, dp.idDetallePedido, p.nombrePlato, dp.cantidad  AS subtotal FROM Factura f INNER JOIN Pedido pe ON pe.idPedido = f.idPedido INNER JOIN DetallePedido dp ON dp.idPedido = pe.idPedido INNER JOIN Plato p ON p.idPlato = dp.idPlato WHERE f.idFactura = @idFactura";

            SqlDataAdapter da = new SqlDataAdapter(consulta, oConex.MtAbrirConexion());
            da.SelectCommand.Parameters.AddWithValue("@idFactura", idFactura);

            DataTable tabla = new DataTable();
            da.Fill(tabla);
            oConex.MtCerrarConexion();
            return tabla;
        }

    }
}