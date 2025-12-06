using AppRestoSoft.Datos;
using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClProveedorL
    {
        public bool MtCrearProveedor(string nombre, string telefono, string direccion, string correo)
        {

            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();


            cn.Open();


            string query = @"INSERT INTO proveedor
                    (nombre, telefono, direccion, correo, estado)
                    VALUES (@nombre, @telefono, @direccion, @correo, 1)";


            SqlCommand cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@telefono", telefono);
            cmd.Parameters.AddWithValue("@direccion", direccion);
            cmd.Parameters.AddWithValue("@correo", correo);


            int filas = cmd.ExecuteNonQuery();


            oConex.MtCerrarConexion();


            return filas > 0;
        }
        public bool MtEditarProveedor(int idProveedor, string nombre, string telefono, string direccion, string correo)
        {

            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();


            cn.Open();


            string query = @"UPDATE proveedor
                     SET nombre = @nombre,
                         telefono = @telefono,
                         direccion = @direccion,
                         correo = @correo
                     WHERE idProveedor = @idProveedor";


            SqlCommand cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@idProveedor", idProveedor);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@telefono", telefono);
            cmd.Parameters.AddWithValue("@direccion", direccion);
            cmd.Parameters.AddWithValue("@correo", correo);


            int filas = cmd.ExecuteNonQuery();


            oConex.MtCerrarConexion();


            return filas > 0;
        }
        public bool MtEliminarProveedor(int idProveedor)
        {

            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();


            cn.Open();


            string query = @"UPDATE proveedor
                     SET estado = 0
                     WHERE idProveedor = @idProveedor";


            SqlCommand cmd = new SqlCommand(query, cn);

            cmd.Parameters.AddWithValue("@idProveedor", idProveedor);


            int filas = cmd.ExecuteNonQuery();


            oConex.MtCerrarConexion();


            return filas > 0;
        }
        public bool MtRegistrarProveedor(ClProovedor obj)
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();

            string query = @"INSERT INTO proovedor (nombre, telefono, email)
                         VALUES (@nombre, @telefono, @email)";

            SqlCommand cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@nombre", obj.nombre);
            cmd.Parameters.AddWithValue("@telefono", obj.telefono);
            cmd.Parameters.AddWithValue("@email", obj.email);

            int filas = cmd.ExecuteNonQuery();

            oConex.MtCerrarConexion();

            return filas > 0;
        }

        public DataTable MtListarProveedores()
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();
            string query = "SELECT idProovedor, nombre FROM proovedor ORDER BY nombre";

            SqlDataAdapter da = new SqlDataAdapter(query, cn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            oConex.MtCerrarConexion();
            return dt;
        }
        
    }
}