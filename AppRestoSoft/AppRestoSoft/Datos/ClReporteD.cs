using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClReporteD
    {
        ClConexion oConex = new ClConexion();
        public DataTable ObtenerMesas()
        {
            string consulta = "SELECT idMesa, numeroMesa FROM mesa";

            SqlDataAdapter da = new SqlDataAdapter(consulta, oConex.MtAbrirConexion());
            DataTable dt = new DataTable();
            da.Fill(dt);

            oConex.MtCerrarConexion();
            return dt;
        }

        public DataTable ObtenerVentas(int idMesa)
        {
            string consulta = @"
                SELECT 
                    m.numeroMesa AS Mesa,
                    pl.nombrePlato AS Plato,
                    p.observaciones AS Observaciones,
                    ep.estadoPedido AS Estado
                FROM pedido p
                INNER JOIN pedidoMesa pm ON pm.idPedido = p.idPedido
                INNER JOIN mesa m ON m.idMesa = pm.idMesa
                INNER JOIN detallePedido dp ON dp.idPedido = p.idPedido
                INNER JOIN plato pl ON pl.idPlato = dp.idPlato
                INNER JOIN estadoPedido ep ON ep.idEstadoPedido = p.idEstadoPedido
                WHERE 1 = 1";

            if (idMesa != 0)
            {
                consulta += " AND m.idMesa = @IdMesa";
            }

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            if (idMesa != 0)
            {
                cmd.Parameters.AddWithValue("@IdMesa", idMesa);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            oConex.MtCerrarConexion();
            return dt;
        }
    }
}