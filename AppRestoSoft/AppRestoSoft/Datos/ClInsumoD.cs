using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using AppRestoSoft.Datos;
using AppRestoSoft.Logica;

namespace gestionInventario.Datos
{
    public class ClInsumoD
    {


        public ClConexion oConex = new ClConexion();
        public int MtRegistrarInsumo(ClInsumo insumo)
        {
            string consulta = @"INSERT INTO Insumo 
            (nombre, unidadMedida, cantidadActual, costoUnitario, stock, estado, idProovedor)
            VALUES (@nombre, @unidad, @cantidad, @costo, @stock, @estado, @idProovedor)";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", insumo.nombre);
            cmd.Parameters.AddWithValue("@unidad", insumo.unidadMedida);
            cmd.Parameters.AddWithValue("@cantidad", insumo.cantidadActual);
            cmd.Parameters.AddWithValue("@costo", insumo.costoUnitario);
            cmd.Parameters.AddWithValue("@stock", insumo.stock);
            cmd.Parameters.AddWithValue("@estado", insumo.estado);
            cmd.Parameters.AddWithValue("@idProovedor", insumo.idProovedor);

            int resultado = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return resultado > 0 ? resultado : 0;
        }


        public int MtEditarInsumo(ClInsumo insumo)
        {
            string consulta = @"UPDATE inventarioDetalle
SET cantidad = @cantidad
WHERE idInsumo = @id;
";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@id", insumo.idInsumo);
            cmd.Parameters.AddWithValue("@cantidad", insumo.cantidadActual);

            int resultado = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return resultado > 0 ? resultado : 0;
        }


        public int MtEliminarInsumo(ClInsumo insumo)
        {
            string consulta = "DELETE FROM Insumo WHERE idInsumo=@id";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@id", insumo.idInsumo);

            int resultado = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return resultado > 0 ? resultado : 0;
        }


        public List<ClInsumo> MtListarInsumos()
        {
            List<ClInsumo> lista = new List<ClInsumo>();

            string consulta = @"
    SELECT 
        i.idInsumo,
        i.nombre,
        i.unidadMedida,
        i.cantidadActual,
        i.costoUnitario,
        i.stock,
        i.estado,
        i.idProovedor,
        p.nombre AS NombreProveedor
    FROM insumo  i
    INNER JOIN proovedor p 
        ON i.idProovedor = p.idProovedor";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                ClInsumo insumo = new ClInsumo();

                insumo.idInsumo = dr.GetInt32(0);
                insumo.nombre = dr.IsDBNull(1) ? "" : dr.GetString(1);
                insumo.unidadMedida = dr.IsDBNull(2) ? "" : dr.GetString(2);
                insumo.cantidadActual = dr.IsDBNull(3) ? 0 : dr.GetDecimal(3);
                insumo.costoUnitario = dr.IsDBNull(4) ? 0 : dr.GetDecimal(4);
                insumo.stock = dr.IsDBNull(5) ? 0 : Convert.ToDecimal(dr["stock"]);
                insumo.estado = dr.IsDBNull(6) ? false : dr.GetBoolean(6);
                insumo.idProovedor = dr.IsDBNull(7) ? 0 : dr.GetInt32(7);
                insumo.nombreProovedor = dr.GetString(8);

                lista.Add(insumo);
            }

            dr.Close();
            oConex.MtCerrarConexion();

            return lista;
        }


        public decimal MtObtenerStockActual(int idInsumo)
        {
            string sql = "SELECT stock FROM insumo WHERE idInsumo = @id";
            SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@id", idInsumo);

            object result = cmd.ExecuteScalar();
            oConex.MtCerrarConexion();

            return result != null ? Convert.ToDecimal(result) : 0;
        }


        public bool MtActualizarStock(int idInsumo, decimal nuevoStock)
        {
            try
            {
                string sql = "UPDATE insumo SET stock = @stock WHERE idInsumo = @id";
                SqlCommand cmd = new SqlCommand(sql, oConex.MtAbrirConexion());

                cmd.Parameters.AddWithValue("@stock", nuevoStock);
                cmd.Parameters.AddWithValue("@id", idInsumo);

                cmd.ExecuteNonQuery();
                oConex.MtCerrarConexion();

                return true;
            }
            catch
            {
                return false;
            }
        }


    }

}
