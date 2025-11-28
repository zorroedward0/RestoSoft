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

        public DataTable MtObtenerPedidoCompletoPorMesa(int numeroMesa)
        {
            ClConexion oCon = new ClConexion();

            string consulta = @"select m.numeroMesa, p.idPedido, ep.estadoPedido, pl.nombrePlato, dp.cantidad, pl.precio, (dp.cantidad * pl.precio) as subtotal from mesa m inner join pedidoMesa pm on m.idMesa = pm.idMesa inner join pedido p on pm.idPedido = p.idPedido inner join estadoPedido ep on p.idEstadoPedido = ep.idEstadoPedido inner join detallePedido dp on p.idPedido = dp.idPedido inner join plato pl on dp.idPlato = pl.idPlato where m.numeroMesa = @numeroMesa order by pl.nombrePlato asc;
";

            SqlDataAdapter da = new SqlDataAdapter(consulta, oCon.MtAbrirConexion());
            da.SelectCommand.Parameters.AddWithValue("@numeroMesa", numeroMesa);

            DataTable tabla = new DataTable();
            da.Fill(tabla);

            return tabla;
        }


        public int MtObtenerTotalMesa(int numeroMesa)
        {
            ClConexion oCon = new ClConexion();

            string consulta = @"select sum(dp.cantidad * pl.precio) as totalpedido from mesa m inner join pedidomesa pm on m.idmesa = pm.idmesa inner join pedido p on pm.idpedido = p.idpedido inner join detallepedido dp on p.idpedido = dp.idpedido inner join plato pl on dp.idplato = pl.idplato where m.numeromesa = @numeroMesa;";

            SqlCommand cmd = new SqlCommand(consulta, oCon.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@numeroMesa", numeroMesa);

            var resultado = cmd.ExecuteScalar();

            oCon.MtCerrarConexion();

            return resultado == DBNull.Value ? 0 : Convert.ToInt32(resultado);


        }


        public bool MtCambiarEstadoPedidoPorMesa(int numeroMesa, int estadoPedido)
        {
            string consulta = @"update p set p.idEstadoPedido = @estado from pedido p inner join pedidoMesa pm on pm.idPedido = p.idPedido inner join mesa m on m.idMesa = pm.idMesa where m.numeroMesa = @numeroMesa;";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@estado", estadoPedido);
            cmd.Parameters.AddWithValue("@numeroMesa", numeroMesa);

            int filas = cmd.ExecuteNonQuery();

            oConex.MtCerrarConexion();

            return filas > 0;
        }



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

        
        public bool CrearPedidoMesa(int idMesa, int idPedido)
        {
            string consulta = "insert into pedidoMesa (idPedido,idMesa) values (@idPedido,@idMesa)";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@idPedido", idPedido);
            cmd.Parameters.AddWithValue("@idMesa", idMesa);

            int insertar = cmd.ExecuteNonQuery();

            oConex.MtCerrarConexion();

            return insertar > 0;

        }

        public int CrearPedido(int idEmpleado , int idCliente)
        {

            string consulta = "insert into pedido (observaciones,idEmpleado,idCliente,idEstadoPedido) output inserted.idPedido  values (@observaciones,@idEmpleado,@idCliente,@idEstadoPedido)";

            SqlCommand cmd = new SqlCommand(consulta,oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@observaciones","Sin Observaciones");
            cmd.Parameters.AddWithValue("@idEmpleado", idEmpleado);
            cmd.Parameters.AddWithValue("@idCliente", idCliente);
            cmd.Parameters.AddWithValue("@idEstadoPedido", 1);


            int id = (int)cmd.ExecuteScalar();
            oConex.MtCerrarConexion();

            return id;
        }


        public bool CrearDetallePedido (int idPedido, int idPlato,int cantidad)
        {
            string consulta = "insert into detallePedido (idPedido,idPlato,cantidad) values (@idPedido,@idPlato,@cantidad)";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@idPedido", idPedido);
            cmd.Parameters.AddWithValue("@idPlato", idPlato);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);

            int insertar = cmd.ExecuteNonQuery();

            oConex.MtCerrarConexion();
            return insertar > 0;
        }






    }
}