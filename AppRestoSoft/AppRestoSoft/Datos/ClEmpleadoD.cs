using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using asistenciaN.Modelo;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace asistenciaN.Datos
{
    public class ClEmpleadoD
    {
        ClConexion conexion = new ClConexion();

        public ClEmpleado ObtenerEmpleadoPorDocumento(string documento)
        {
            using (SqlConnection cn = conexion.MtAbrirConexion())
            {
                string sql = "SELECT * FROM Empleado WHERE documento = @doc AND estado = 1";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@doc", documento);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new ClEmpleado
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

        public ClEmpleado MtLogin(string userE, string pass)
        {
            ClConexion oConexion = new ClConexion();
            ClEmpleado oEmpleado = null;

            string consulta = $"select * from empleado as e where e.email = @userE";

            SqlCommand cmd = new SqlCommand(consulta, oConexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@userE", userE);

            SqlDataAdapter adaptador = new SqlDataAdapter(cmd);

            DataTable tblDatos = new DataTable();
            adaptador.Fill(tblDatos);
            if (tblDatos.Rows.Count > 0)
            {
                string hashDatos = tblDatos.Rows[0]["contraseña"].ToString();
                var hashContraseña = new PasswordHasher<string>();
                var verificacion = hashContraseña.VerifyHashedPassword(null, hashDatos, pass);

                if (verificacion == PasswordVerificationResult.Success)
                {
                    oEmpleado = new ClEmpleado();
                    oEmpleado.idEmpleado = int.Parse(tblDatos.Rows[0]["idEmpleado"].ToString());
                    oEmpleado.nombre = tblDatos.Rows[0]["nombre"].ToString();
                    oEmpleado.apellido = tblDatos.Rows[0]["apellido"].ToString();
                    oEmpleado.telefono = tblDatos.Rows[0]["telefono"].ToString();
                    oEmpleado.email = tblDatos.Rows[0]["email"].ToString();

                    oEmpleado.contraseña = null;
                }


            }
            return oEmpleado;
        }
        public bool MtRegistro(ClEmpleado Registro)
        {
            ClConexion oConexion = new ClConexion();
            SqlConnection conexion = oConexion.MtAbrirConexion();

            var hashDatos = new PasswordHasher<string>();
            string hasContraseña = hashDatos.HashPassword(null, Registro.contraseña);

            string consulta = $"insert into empleado (nombre,apellido,documento,telefono,email,contraseña,estado,idRol) values (@nombre,@apellido,@documento,@telefono,@email,@contraseña,@estado,@idRol)";

            SqlCommand registroDatos = new SqlCommand(consulta, conexion);
            registroDatos.Parameters.AddWithValue("@nombre", Registro.nombre);
            registroDatos.Parameters.AddWithValue("@apellido", Registro.apellido);
            registroDatos.Parameters.AddWithValue("@documento", Registro.documento);
            registroDatos.Parameters.AddWithValue("@telefono", Registro.telefono);
            registroDatos.Parameters.AddWithValue("@email", Registro.email);
            registroDatos.Parameters.AddWithValue("@contraseña", hasContraseña);
            registroDatos.Parameters.AddWithValue("@estado", Registro.estado);


            int registro = registroDatos.ExecuteNonQuery();

            return registro > 0;
        }
        public List<ClRol> MtListarRol()
        {
            string consulta = "select * from rol";
            ClRol rol = new ClRol();
            List<ClRol> listaRol = new List<ClRol>();
            SqlCommand cmd = new SqlCommand(consulta, conexion.MtAbrirConexion());
            SqlDataReader adaptador = cmd.ExecuteReader();
            while (adaptador.Read())
            {
                listaRol.Add(new ClRol
                {
                    idRol = adaptador.GetInt32(0),
                    nombreRol = adaptador.GetString(1), 
                });
            }
            adaptador.Close();
            conexion.MtCerrarConexion();
            return listaRol; 
        }


    }
    

}