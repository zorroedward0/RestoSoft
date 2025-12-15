using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace AppRestoSoft.Logica
{
    public class ClPedidoD
    {
        ClConexion oConex = new ClConexion();

        public List<ClPedidoCocina> ListarCocina()
        {
            List<ClPedidoCocina> lista = new List<ClPedidoCocina>();
            string sql = "SELECT m.numeroMesa AS Mesa, pl.nombrePlato AS Plato, p.observaciones AS Observaciones, ep.estadoPedido AS Estado FROM pedido p INNER JOIN pedidoMesa pm ON pm.idPedido = p.idPedido INNER JOIN mesa m ON m.idMesa = pm.idMesa INNER JOIN detallePedido dp ON dp.idPedido = p.idPedido INNER JOIN plato pl ON pl.idPlato = dp.idPlato INNER JOIN estadoPedido ep ON ep.idEstadoPedido = p.idEstadoPedido ORDER BY m.numeroMesa, p.idPedido";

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
                });
            }

            dr.Close();
            oConex.MtCerrarConexion();
            return lista;
        }

        public DataTable MtObtenerPedidoActivoMesa(int idMesa)
        {
            string sql = "SELECT TOP 1 p.idPedido, p.idEstadoPedido, ep.estadoPedido, m.numeroMesa FROM pedido p INNER JOIN pedidoMesa pm ON pm.idPedido = p.idPedido INNER JOIN mesa m ON m.idMesa = pm.idMesa INNER JOIN estadoPedido ep ON ep.idEstadoPedido = p.idEstadoPedido WHERE m.idMesa = @idMesa AND p.idEstadoPedido NOT IN (6,7) ORDER BY p.idPedido DESC";

            SqlDataAdapter da = new SqlDataAdapter(sql, oConex.MtAbrirConexion());
            da.SelectCommand.Parameters.AddWithValue("@idMesa", idMesa);

            DataTable tabla = new DataTable();
            da.Fill(tabla);

            oConex.MtCerrarConexion();
            return tabla;
        }

        public DataTable MtObtenerPlatosPedido(int idPedido)
        {
            string sql = "select pl.nombrePlato, pl.imagen, dp.cantidad, pl.precio, dp.idDetallePedido, dp.idPlato, dp.idPedido, (dp.cantidad * pl.precio) as subtotal from detallePedido dp inner join plato pl on pl.idPlato = dp.idPlato where dp.idPedido = @idPedido and (dp.idEstadoDetallePedido is null or dp.idEstadoDetallePedido = 1)";


            SqlDataAdapter da = new SqlDataAdapter(sql, oConex.MtAbrirConexion());
            da.SelectCommand.Parameters.AddWithValue("@idPedido", idPedido);

            DataTable tabla = new DataTable();
            da.Fill(tabla);

            oConex.MtCerrarConexion();
            return tabla;
        }

        public DataTable MtObtenerPlatoPorDetalle(int idDetallePedido)
        {
            string sql = "select pl.nombrePlato, pl.imagen, dp.cantidad, pl.precio, dp.idDetallePedido, dp.idPlato, dp.idPedido, (dp.cantidad * pl.precio) as subtotal from detallePedido dp inner join plato pl on pl.idPlato = dp.idPlato where dp.idDetallePedido = @idDetallePedido";

            SqlDataAdapter da = new SqlDataAdapter(sql, oConex.MtAbrirConexion());
            da.SelectCommand.Parameters.AddWithValue("@idDetallePedido", idDetallePedido);

            DataTable tabla = new DataTable();
            da.Fill(tabla);

            oConex.MtCerrarConexion();
            return tabla;
        }



        public int MtObtenerTotalMesa(int numeroMesa)
        {
            string sql = "SELECT SUM(dp.cantidad * pl.precio) AS totalpedido FROM pedido p INNER JOIN pedidoMesa pm ON pm.idPedido = p.idPedido INNER JOIN mesa m ON m.idMesa = pm.idMesa INNER JOIN detallePedido dp ON p.idPedido = dp.idPedido INNER JOIN plato pl ON dp.idPlato = pl.idPlato WHERE m.numeroMesa = @numeroMesa AND p.idEstadoPedido NOT IN (6,7)";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@numeroMesa", numeroMesa);

            var result = cmd.ExecuteScalar();
            oConex.MtCerrarConexion();

            return result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public bool MtCambiarEstadoPedidoPorMesa(int numeroMesa, int estadoPedido)
        {
            string sql = "UPDATE p SET p.idEstadoPedido = @estado FROM pedido p INNER JOIN pedidoMesa pm ON pm.idPedido = p.idPedido INNER JOIN mesa m ON m.idMesa = pm.idMesa WHERE m.numeroMesa = @numeroMesa";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@estado", estadoPedido);
            cmd.Parameters.AddWithValue("@numeroMesa", numeroMesa);

            int filas = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return filas > 0;
        }

        public DataTable MtNotificacionPedido(int idEmpleado)
        {
            string consulta = "SELECT pm.idMesa, p.idPedido FROM pedido p INNER JOIN pedidomesa pm ON pm.idPedido = p.idPedido WHERE p.idEmpleado = @idEmpleado AND p.idEstadoPedido = 3";
            SqlDataAdapter da = new SqlDataAdapter(consulta, oConex.MtAbrirConexion());
            da.SelectCommand.Parameters.AddWithValue("@idEmpleado", idEmpleado);

            DataTable tabla = new DataTable();
            da.Fill(tabla);
            oConex.MtCerrarConexion();
            return tabla;
        }

        public bool MtCambiadoEstadoPedido(int idEstadoPedido, int idPedido)
        {
            string sql = "UPDATE pedido SET idEstadoPedido = @idEstadoPedido WHERE idPedido = @idPedido";
            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idEstadoPedido", idEstadoPedido);
            cmd.Parameters.AddWithValue("@idPedido", idPedido);

            int filas = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
            return filas > 0;
        }


        public bool CambiarEstadoDetalle(int idDetalle, string estado)
        {
            string sql = "UPDATE detallePedido SET estado = @estado WHERE idDetallePedido = @idDetalle";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@idDetalle", idDetalle);

            int filas = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return filas > 0;
        }

        public bool CrearPedidoMesa(int idMesa, int idPedido)
        {
            string sql = "INSERT INTO pedidoMesa (idPedido, idMesa) VALUES (@idPedido, @idMesa)";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idPedido", idPedido);
            cmd.Parameters.AddWithValue("@idMesa", idMesa);

            int insertar = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return insertar > 0;
        }

        public int CrearPedido(int idEmpleado, int idCliente, string observaciones)
        {
            string sql = "INSERT INTO pedido (observaciones, idEmpleado, idCliente, idEstadoPedido) OUTPUT INSERTED.idPedido VALUES (@observaciones, @idEmpleado, @idCliente, 1)";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idEmpleado", idEmpleado);
            cmd.Parameters.AddWithValue("@idCliente", idCliente);
            cmd.Parameters.AddWithValue("@observaciones", observaciones);

            int id = (int)cmd.ExecuteScalar();
            oConex.MtCerrarConexion();

            return id;
        }

        public bool CrearDetallePedido(int idPedido, int idPlato, int cantidad)
        {
            string sql = "INSERT INTO detallePedido (idPedido, idPlato, cantidad) VALUES (@idPedido, @idPlato, @cantidad)";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idPedido", idPedido);
            cmd.Parameters.AddWithValue("@idPlato", idPlato);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);

            int insertar = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return insertar > 0;
        }

        public bool devolucionPedido(DateTime fecha, string motivo, decimal montoDevolucion, int idPedido)
        {
            string sql = "INSERT INTO devolucion (fecha, motivo, montoDevolucion, idPedido) VALUES (@fecha, @motivo, @montoDevolucion, @idPedido)";

            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@fecha", fecha);
            cmd.Parameters.AddWithValue("@motivo", motivo);
            cmd.Parameters.AddWithValue("@montoDevolucion", montoDevolucion);
            cmd.Parameters.AddWithValue("@idPedido", idPedido);

            int insertar = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return insertar > 0;
        }

        public bool agregarPlatoPedido(int idPlato, int cantidad, int idPedido)
        {
            string consulta = "insert into detallePedido (idPlato,cantidad,idPedido) values (@idPlato,@cantidad,@idPedido)";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@idPlato", idPlato);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@idPedido", idPedido);

            int insertar = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
            return insertar > 0;
        }

        public bool cambioPlatoPedido(int idDetallePedido, string observacion, int idPlato, int idPlatoCambio)
        {
            string consulta = "insert into cambioPlato (idDetallePedido,observacion,idPlato,idPlatoCambio) values (@idDetallePedido,@observacion,@idPlato,@idPlatoCambio)";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@idDetallePedido", idDetallePedido);
            cmd.Parameters.AddWithValue("@observacion", observacion);
            cmd.Parameters.AddWithValue("@idPlato", idPlato);
            cmd.Parameters.AddWithValue("@idPlatoCambio", idPlatoCambio);

            int insertar = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
            return insertar > 0;
        }

        public bool cambioPlatoPedidoT(int idPedido, int idPlatoCambio)
        {
            string consulta = "insert into detallePedido (idPedido,idPlato,cantidad) values (@idPedido,@idPlato,@cantidad)";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("idPedido", idPedido);
            cmd.Parameters.AddWithValue("idPlato", idPlatoCambio);
            cmd.Parameters.AddWithValue("@cantidad", 1);

            int insertar = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
            return insertar > 0;
        }
        public bool borrarPedidoAntiguo(int idDetallePedido)
        {
            string consulta = "update detallePedido set idEstadoDetallePedido = 2 where idDetallePedido = @idDetallePedido";
            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@idDetallePedido", idDetallePedido);

            int insertar = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
            return insertar > 0;
        }

        public bool actualizarCantidadCambio(int idDetallePedido)
        {
            string consulta = "update detallePedido set cantidad = cantidad - 1 where idDetallePedido = @idDetallePedido";
            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@idDetallePedido", idDetallePedido);

            int insertar = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
            return insertar > 0;
        }
    }
}
