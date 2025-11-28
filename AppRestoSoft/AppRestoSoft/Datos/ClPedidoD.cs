using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClPedidoD
    {
        ClConexion oConex = new ClConexion();
        public List<ClPedidoCocina> ListarCocina()
        {
            List<ClPedidoCocina> lista = new List<ClPedidoCocina>();

            string sql = @"
        SELECT 
    m.numeroMesa AS Mesa,
    pl.nombrePlato AS Plato,
    p.observaciones AS Observaciones, 
    ep.estadoPedido AS Estado
FROM pedido p
INNER JOIN pedidoMesa pm 
    ON pm.idPedido = p.idPedido
INNER JOIN mesa m 
    ON m.idMesa = pm.idMesa
INNER JOIN detallePedido dp 
    ON dp.idPedido = p.idPedido
INNER JOIN plato pl 
    ON pl.idPlato = dp.idPlato
INNER JOIN estadoPedido ep 
    ON ep.idEstadoPedido = p.idEstadoPedido
ORDER BY m.numeroMesa, p.idPedido";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new ClPedidoCocina
                {
                    Mesa = dr.IsDBNull(0) ? "" : dr.GetInt32(0).ToString(),
                    Plato = dr.IsDBNull(1) ? "" : dr.GetString(1),
                    Observaciones = dr["Observaciones"] == DBNull.Value ? "" : dr["Observaciones"].ToString(),
                    Estado = dr.IsDBNull(3) ? "PENDIENTE" : dr.GetString(3),
                    idDetallePedido = dr.IsDBNull(4) ? 0 : dr.GetInt32(4)
                });
            }

            dr.Close();
            oConex.MtCerrarConexion();
            return lista;
        }

        // Cambiar estado de un detalle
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

        // Crear pedido
        public int CrearPedido(int numeroMesa, string observaciones)
        {
            string sql = @"INSERT INTO pedido (estado, observaciones, idEmpleado, idCliente)
                           OUTPUT INSERTED.idPedido
                           VALUES ('PENDIENTE', @obs, 1, 1)";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@obs", observaciones ?? (object)DBNull.Value);

            int idPedido = (int)cmd.ExecuteScalar();

            oConex.MtCerrarConexion();
            return idPedido;
        }

        // Insertar detalle con estado
        public void InsertarDetalle(int idPedido, int idPlato, int cantidad)
        {
            string sql = @"INSERT INTO detallePedido (idPedido, idPlato, cantidad, estado)
                           VALUES (@idPedido, @idPlato, @cantidad, 'PENDIENTE')";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@idPedido", idPedido);
            cmd.Parameters.AddWithValue("@idPlato", idPlato);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);

            cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
        }

    }
}