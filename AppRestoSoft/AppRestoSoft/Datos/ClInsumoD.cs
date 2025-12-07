using AppRestoSoft.Datos;
using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace gestionInventario.Datos
{
    public class ClInsumoD
    {


        ClConexion oConex = new ClConexion();

        public bool MtCrearInsumo(string nombre, string unidadMedida, int cantidad, decimal costo, int idProveedor)
        {
            ClConexion oConex = new ClConexion();

            SqlConnection cn = oConex.MtAbrirConexion();
            cn.Open();

            string query = @"INSERT INTO insumo
            (nombre, unidadMedida, cantidadActual, costoUnitario, estado, idProveedor)
            VALUES (@nombre, @unidadMedida, @cantidad, @costo, 1, @idProveedor)";

            SqlCommand cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@unidadMedida", unidadMedida);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@costo", costo);
            cmd.Parameters.AddWithValue("@idProveedor", idProveedor);

            int filas = cmd.ExecuteNonQuery();

            oConex.MtCerrarConexion();

            return filas > 0;
        }
        public bool MtEntrarInsumo(int idInsumo, int cantidad)
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();
            cn.Open();

            string query = @"UPDATE insumo
                     SET cantidadActual = cantidadActual + @cantidad
                     WHERE idInsumo = @idInsumo";

            SqlCommand cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@idInsumo", idInsumo);

            int filas = cmd.ExecuteNonQuery();

            oConex.MtCerrarConexion();

            return filas > 0;
        }
        public bool MtSacarInsumo(int idInsumo, int cantidad)
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();
            cn.Open();

            string query = @"UPDATE insumo
                     SET cantidadActual = cantidadActual - @cantidad
                     WHERE idInsumo = @idInsumo";

            SqlCommand cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("@idInsumo", idInsumo);

            int filas = cmd.ExecuteNonQuery();

            oConex.MtCerrarConexion();

            return filas > 0;
        }

        public List<ClInsumo> MtListarInsumos()
        {
            string consulta = "SELECT * FROM insumo";
            ClConexion oConexion = new ClConexion();
            List<ClInsumo> lista = new List<ClInsumo>();

            SqlCommand cmd = new SqlCommand(consulta, oConexion.MtAbrirConexion());
            SqlDataReader dataReader = cmd.ExecuteReader();

            while (dataReader.Read())
            {
                ClInsumo insumo = new ClInsumo();
                lista.Add(insumo);

                insumo.idInsumo = dataReader.IsDBNull(0) ? 0 : dataReader.GetInt32(0);
                insumo.nombre = dataReader.IsDBNull(1) ? "Sin nombre" : dataReader.GetString(1);
                insumo.unidadMedida = dataReader.IsDBNull(2) ? "No definida" : dataReader.GetString(2);
                insumo.cantidadActual = dataReader.IsDBNull(3) ? "0" : dataReader.GetString(3);
                insumo.estado = dataReader.IsDBNull(4) ? false : dataReader.GetBoolean(4);
                insumo.idProovedor = dataReader.IsDBNull(5) ? 0 : dataReader.GetInt32(5);
            }

            dataReader.Close();
            oConexion.MtCerrarConexion();

            return lista;
        }

        


    }

}
