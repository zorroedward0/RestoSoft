using AppRestoSoft.Datos;
using asistenciaN.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace asistenciaN.Datos
{
    public class ClEmpleadoD
    {
        ClConexion conexion = new ClConexion();

        public ClEmpleadoM ObtenerEmpleadoPorDocumento(string documento)
        {
            using (SqlConnection cn = conexion.MtAbrirConexion())
            {
                string sql = "SELECT * FROM Empleado WHERE documento = @doc AND estado = 1";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@doc", documento);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new ClEmpleadoM
                    {
                        idEmpleado = Convert.ToInt32(dr["idEmpleado"]),
                        documento = dr["documento"].ToString(),
                        nombre = dr["nombre"].ToString(),
                        apellido = dr["apellido"].ToString(),
                        telefono = dr["telefono"].ToString(),
                        email = dr["email"].ToString(),
                        estado = dr["estado"].ToString(),
                        foto = dr["foto"].ToString()
                    };
                }
            }
            return null;
        }
    }
}