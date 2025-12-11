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

        //Metodos para reporte de asistencia de empleados

        public DataTable ObtenerHorarios(string nombre = "")
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = oConex.MtAbrirConexion())
            {
                string sql = @"
                SELECT 
                    e.nombre,
                    e.apellido,
                    a.dia,
                    a.horaLlegada,
                    a.horaSalida
                FROM empleado e
                INNER JOIN asistencia a
                    ON e.idEmpleado = a.idEmpleado
                WHERE (@nombre = '' 
                       OR e.nombre LIKE '%' + @nombre + '%' 
                       OR e.apellido LIKE '%' + @nombre + '%');
            ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nombre", nombre);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            oConex.MtCerrarConexion();
            return dt;
        }
        //Metodos para sacar el reporte de facturas
        public DataTable ObtenerFacturas(int dia, int mes)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = oConex.MtAbrirConexion())
            {
                string sql = @"
                    SELECT 
                        idFactura,
                        fecha,
                        total,
                        metodoPago,
                        estado,
                        idPedido
                    FROM factura
                    WHERE
                        (@dia = 0 OR DAY(fecha) = @dia)
                        AND (@mes = 0 OR MONTH(fecha) = @mes)
                    ORDER BY fecha ASC;
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@dia", dia);
                cmd.Parameters.AddWithValue("@mes", mes);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            oConex.MtCerrarConexion();
            return dt;
        }
        //Metodos para sacar el los insumos
        public DataTable ObtenerInsumos(string nombreInsumo)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = oConex.MtAbrirConexion())
            {
                string sql = @"
                SELECT 
                    i.idInsumo,
                    i.nombre AS insumo,
                    i.unidadMedida,
                    i.cantidadActual,
                    i.estado,
                    p.nombre AS proveedor,
                    p.telefono,
                    p.email
                FROM insumo AS i
                INNER JOIN proovedor AS p
                    ON i.idProovedor = p.idProovedor
                WHERE (@nombre = '' OR i.nombre LIKE '%' + @nombre + '%')
                ORDER BY i.nombre ASC;
            ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nombre", nombreInsumo);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            oConex.MtCerrarConexion();
            return dt;
        }
    }
}