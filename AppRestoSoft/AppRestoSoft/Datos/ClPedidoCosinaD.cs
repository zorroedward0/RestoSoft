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
        public List<ClPedidoCocina> ListarCocina()
        {
            List<ClPedidoCocina> lista = new List<ClPedidoCocina>();

            string sql = @"
            SELECT 
                M.numeroMesa AS Mesa,
                P.nombrePlato AS Plato,
                PE.observaciones AS Observaciones,
                DP.estado AS Estado,
                DP.idDetallePedido AS idDetallePedido
            FROM detallePedido DP
            INNER JOIN pedido PE ON DP.idPedido = PE.idPedido
            INNER JOIN pedidoMesa PM ON PM.idPedido = PE.idPedido
            INNER JOIN mesa M ON M.idMesa = PM.idMesa
            INNER JOIN plato P ON DP.idPlato = P.idPlato
            WHERE DP.estado IN ('PENDIENTE', 'PREPARANDO')
            ORDER BY M.idMesa, DP.idDetallePedido";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new ClPedidoCocina
                {
                    Mesa = dr["Mesa"].ToString(),
                    Plato = dr["Plato"].ToString(),
                    Observaciones = dr["Observaciones"] == DBNull.Value ? "" : dr["Observaciones"].ToString(),
                    Estado = dr["Estado"].ToString(),
                    idDetallePedido = Convert.ToInt32(dr["idDetallePedido"])
                });
            }

            dr.Close();
            oConex.MtCerrarConexion();
            return lista;
        }

        // Cambiar estado
        public bool CambiarEstadoDetalle(int idDetalle, string estado)
        {
            SqlCommand cmd = new SqlCommand(
                "UPDATE detallePedido SET estado = @estado WHERE idDetallePedido = @idDetalle",
                oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@idDetalle", idDetalle);

            int filas = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return filas > 0;
        }


    }
}