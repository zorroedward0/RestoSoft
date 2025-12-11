using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
	public class ClPedidoCosinaD
	{
        ClConexion oConex = new ClConexion();

        public List<ClPedidoCocina> ListarPedidos()
        {
            List<ClPedidoCocina> lista = new List<ClPedidoCocina>();

            string sql = @"
            SELECT 
            P.idPedido,
            P.observaciones,
            EP.estadoPedido AS Estado
        FROM pedido P
        INNER JOIN estadoPedido EP ON EP.idEstadoPedido = P.idEstadoPedido
        WHERE EP.estadoPedido IN ('PIDIENDO', 'PREPARANDO')
        ORDER BY P.idPedido DESC";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new ClPedidoCocina
                {
                    idPedido = Convert.ToInt32(dr["idPedido"]),
                    Observaciones = dr["Observaciones"].ToString(),
                    Estado = dr["Estado"].ToString()
                });
            }

            dr.Close();
            oConex.MtCerrarConexion();

            return lista;
        }

        public List<ClDetallePedido> ListarDetalles(int idPedido)
        {
            List<ClDetallePedido> lista = new List<ClDetallePedido>();

            string sql = @"
            SELECT
                DP.idDetallePedido,
                DP.idPedido,
                DP.idPlato,
                DP.cantidad,
                PL.nombrePlato
            FROM detallePedido DP
            INNER JOIN plato PL ON PL.idPlato = DP.idPlato
            WHERE DP.idPedido = @idPedido
            ORDER BY DP.idDetallePedido";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idPedido", idPedido);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new ClDetallePedido
                {
                    idDetallePedido = Convert.ToInt32(dr["idDetallePedido"]),
                    idPedido = Convert.ToInt32(dr["idPedido"]),
                    idPlato = Convert.ToInt32(dr["idPlato"]),
                    cantidad = Convert.ToInt32(dr["cantidad"]),
                    nombrePlato = dr["nombrePlato"].ToString()
                });
            }

            dr.Close();
            oConex.MtCerrarConexion();

            return lista;
        }
        public void CambiarEstadoPedido(int idPedido, string nombreEstado)
        {
            try
            {
                SqlConnection con = oConex.MtAbrirConexion();

                SqlCommand cmdGet = new SqlCommand(
                    "SELECT idEstadoPedido FROM estadoPedido WHERE estadoPedido = @estado",
                    con
                );
                cmdGet.Parameters.AddWithValue("@estado", nombreEstado);

                object result = cmdGet.ExecuteScalar();

                if (result == null)
                {
                    throw new Exception("El estado '" + nombreEstado + "' no existe en la tabla estadoPedido.");
                }

                int idEstado = Convert.ToInt32(result);

                SqlCommand cmdUpdate = new SqlCommand(
                    "UPDATE pedido SET idEstadoPedido = @idEstado WHERE idPedido = @idPedido",
                    con
                );

                cmdUpdate.Parameters.AddWithValue("@idEstado", idEstado);
                cmdUpdate.Parameters.AddWithValue("@idPedido", idPedido);

                cmdUpdate.ExecuteNonQuery();
            }
            finally
            {
                oConex.MtCerrarConexion();
            }
        }
    }
}