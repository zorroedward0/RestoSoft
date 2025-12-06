using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using gestionInventario.Datos;
using gestionInventario.Modelo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace gestionInventario.Logica
{
    public class ClInsumoL
    {
        ClConexion oConex = new ClConexion();
        public bool MtCrearInsumo(string nombre, string unidadMedida, string cantidad, bool estado, int idProveedor)
        {

            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();


            cn.Open();


            string query = @"
INSERT INTO insumo (nombre, unidadMedida, cantidadActual, estado, idProovedor)
VALUES (@nombre, @unidadMedida, @cantidad, @estado, @idProveedor)";



            SqlCommand cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@unidadMedida", unidadMedida);
            cmd.Parameters.AddWithValue("@cantidad", cantidad);
            cmd.Parameters.AddWithValue("estado", estado);
            cmd.Parameters.AddWithValue("@idProveedor", idProveedor);



            int filas = cmd.ExecuteNonQuery();


            oConex.MtCerrarConexion();


            return filas > 0;
        }
        public bool MtEntrarInsumo(ClInsumo objInsumo)
        {

            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();






            string query = @"insert into insumo (nombre,unidadMedida,cantidadActual,idProovedor,estado) values (@nombre,@unidadMedida,@cantidadActual,@idProovedor,@estado)";


            SqlCommand cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@nombre", objInsumo.nombre);
            cmd.Parameters.AddWithValue("@unidadMedida", objInsumo.unidadMedida);
            cmd.Parameters.AddWithValue("@cantidadActual", objInsumo.cantidadActual);
            cmd.Parameters.AddWithValue("@idProovedor", objInsumo.idProovedor);
            cmd.Parameters.AddWithValue("@estado", objInsumo.estado);



            int filas = cmd.ExecuteNonQuery();


            oConex.MtCerrarConexion();


            return filas > 0;
        }

        public bool MtSacarInsumo(int idInsumo)
        {

            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();



            string query = @"DELETE FROM insumo WHERE idInsumo = @idInsumo";

            SqlCommand cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@idInsumo", idInsumo);

            int filas = cmd.ExecuteNonQuery();

            oConex.MtCerrarConexion();

            return filas > 0;
        }
        public DataTable MtListarInsumos()
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();

            string query = @"
            SELECT 
                i.idInsumo,
                i.nombre,
                i.unidadMedida,
                i.cantidadActual,
                i.estado,
                i.idProovedor,
                ISNULL(p.nombre, '') AS NombreProveedor
            FROM insumo i
            LEFT JOIN proovedor p ON i.idProovedor = p.idProovedor
            ORDER BY i.nombre
        ";

            DataTable dt = new DataTable();

            using (SqlDataAdapter da = new SqlDataAdapter(query, cn))
            {
                da.Fill(dt);
            }

            return dt;
        }

        public string MtAjustarInsumo(int idInsumo,string nombre, string unidadMedida, string cantidadActual,bool estado, int idProovedor)
        {
            SqlConnection cn = oConex.MtAbrirConexion();

            string query = @"
UPDATE insumo 
SET 
    nombre = @nombre,
    unidadMedida = @unidadMedida,
    cantidadActual = @cantidadActual,
    estado = @estado,
    idProovedor = @idProovedor
WHERE idInsumo = @idInsumo
";

            SqlCommand cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@idInsumo", idInsumo);
            cmd.Parameters.AddWithValue("@nombre",nombre );
            cmd.Parameters.AddWithValue("@unidadMedida", unidadMedida);
            cmd.Parameters.AddWithValue("@cantidadActual", cantidadActual);
            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@idProovedor",idProovedor );

         

            

            int filas = cmd.ExecuteNonQuery();

            cmd.Dispose();

            oConex.MtCerrarConexion();

            if (filas > 0)
                return "Ajuste realizado correctamente.";
            else
                return "No se pudo ajustar el insumo.";
        }



    }
}
