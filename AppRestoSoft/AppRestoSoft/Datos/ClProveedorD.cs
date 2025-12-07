using AppRestoSoft.Logica;
using AppRestoSoft.Modelo;
using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Datos
{
    public class ClProveedorD
    {
        public ClConexion oConex = new ClConexion();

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

        public List<ClProovedor> MtTraerProveedorId(int idProovedor)
        {
            List<ClProovedor> listarProvedores = new List<ClProovedor>();
            ClConexion oConex = new ClConexion();


            string consulta = "select * from proovedor where idProovedor = @idProovedor";
            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idProovedor", idProovedor);

            SqlDataReader dataReader = cmd.ExecuteReader();
            while (dataReader.Read())
            {
                ClProovedor provedor = new ClProovedor();
                listarProvedores.Add(provedor);

                provedor.idProovedor = dataReader.GetInt32(0);
                provedor.nombre = dataReader.GetString(1);
                provedor.telefono = dataReader.GetString(2);
                provedor.email = dataReader.GetString(3);

            }
            dataReader.Close();
            oConex.MtCerrarConexion();
            return listarProvedores;
        }
        public List<ClProovedor> MtTraerProveedor()
        {
            List<ClProovedor> listarProvedores = new List<ClProovedor>();
            ClConexion oConex = new ClConexion();


            string consulta = "select * from proovedor";
            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            SqlDataReader dataReader = cmd.ExecuteReader();
            while (dataReader.Read())
            {
                ClProovedor provedor = new ClProovedor();
                listarProvedores.Add(provedor);

                provedor.idProovedor = dataReader.GetInt32(0);
                provedor.nombre = dataReader.GetString(1);
                provedor.telefono = dataReader.GetString(2);
                provedor.email = dataReader.GetString(3);

            }
            dataReader.Close();
            oConex.MtCerrarConexion();
            return listarProvedores;
        }
        public bool MtEliminarProveedor(int idProveedor)
        {
            MtDesasociarInsumosProveedor(idProveedor);
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();
            string consulta = "delete from proovedor where idProovedor = @id";
            SqlCommand cmd = new SqlCommand(consulta, cn);
            cmd.Parameters.AddWithValue("@id", idProveedor);
            int filas = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
            return filas > 0;
        }

        public bool MtEditarProveedor(ClProovedor proveedor)
        {
            string consulta = "update proovedor set nombre = @nombre, telefono = @telefono, email = @correo where idProovedor = @idProovedor";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idProovedor", proveedor.idProovedor);
            cmd.Parameters.AddWithValue("@nombre", proveedor.nombre);
            cmd.Parameters.AddWithValue("@telefono", proveedor.telefono);
            cmd.Parameters.AddWithValue("@correo", proveedor.email);

            int resultado = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            return resultado > 0;
        }

        public int MtEliminarProveedor(ClProovedor proveedor)
        {


            string consulta = $"delete from proveedor where idProveedor = @idProveedor";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idProovedor", proveedor.idProovedor);

            int resultado = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();

            if (resultado > 0)
            {
                return resultado;
            }
            else
            {
                return 0;
            }
        }


        public ClProovedor MtObtenerProveedorPorId(int id)
        {

            string query = @"SELECT idProovedor, nombre, telefono, email
                     FROM proovedor
                     WHERE idProovedor = @id";

            SqlCommand cmd = new SqlCommand(query, oConex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@id", id);

            SqlDataReader dataReader = cmd.ExecuteReader();
            ClProovedor proveedor = new ClProovedor();

            while (dataReader.Read())
            {
                if (dataReader.IsDBNull(0))
                {
                    proveedor.idProovedor = 0;
                }
                else
                {
                    proveedor.idProovedor = dataReader.GetInt32(0);
                }
                if (dataReader.IsDBNull(1))
                {
                    proveedor.nombre = "";
                }
                else
                {
                    proveedor.nombre = dataReader.GetString(1);
                }
                if (dataReader.IsDBNull(2))
                {
                    proveedor.telefono = "";
                }
                else
                {
                    proveedor.telefono = dataReader.GetString(2);
                }
                if (dataReader.IsDBNull(3))
                {
                    proveedor.email = "";
                }
                else
                {
                    proveedor.email = dataReader.GetString(3);
                }
            }
            oConex.MtCerrarConexion();

            return proveedor;

        }
        public string MtObtenerNombreProveedor(int idProveedor)
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();

            string query = @"SELECT nombre FROM proovedor WHERE idProovedor = @idProovedor";

            SqlCommand cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@idProovedor", idProveedor);

            object resultado = cmd.ExecuteScalar();

            oConex.MtCerrarConexion();

            return resultado?.ToString();
        }
        public bool MtDesasociarInsumosProveedor(int idProveedor)
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();
            string consulta = "update insumo set idProovedor = NULL where idProovedor = @id";
            SqlCommand cmd = new SqlCommand(consulta, cn);
            cmd.Parameters.AddWithValue("@id", idProveedor);
            int filas = cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
            return filas >= 0;
        }
        public DataTable MtListarProveedores()
        {
            ClConexion oConex = new ClConexion();
            SqlConnection cn = oConex.MtAbrirConexion();

            string query = @"
            SELECT 
                p.idProovedor,
                p.nombre
                FROM proovedor p";

            DataTable dt = new DataTable();

            using (SqlDataAdapter da = new SqlDataAdapter(query, cn))
            {
                da.Fill(dt);
            }

            return dt;
        }
    }
}