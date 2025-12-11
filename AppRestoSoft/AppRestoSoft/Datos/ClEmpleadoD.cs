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
                        estado = Convert.ToInt32(dr["estado"]),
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
                    oEmpleado.estado = int.Parse(tblDatos.Rows[0]["estado"].ToString());
                    oEmpleado.foto = tblDatos.Rows[0]["foto"].ToString();
                    oEmpleado.idRol = int.Parse(tblDatos.Rows[0]["idRol"].ToString());

                    oEmpleado.contraseña = null;
                }


            }
            return oEmpleado;
        }
        public bool MtRegistro(ClEmpleado Registro)
        {
            ClConexion oConexion = new ClConexion();

            var hashDatos = new PasswordHasher<string>();
            string hasContraseña = hashDatos.HashPassword(null, Registro.contraseña);

            string consulta = $"insert into empleado (nombre,apellido,documento,telefono,email,contraseña,estado,foto,idRol) values (@nombre,@apellido,@documento,@telefono,@email,@contraseña,@estado,@foto,@idRol)";

            SqlCommand registroDatos = new SqlCommand(consulta, conexion.MtAbrirConexion());

            registroDatos.Parameters.AddWithValue("@nombre", Registro.nombre);
            registroDatos.Parameters.AddWithValue("@apellido", Registro.apellido);
            registroDatos.Parameters.AddWithValue("@documento", Registro.documento);
            registroDatos.Parameters.AddWithValue("@telefono", Registro.telefono);
            registroDatos.Parameters.AddWithValue("@email", Registro.email);
            registroDatos.Parameters.AddWithValue("@contraseña", hasContraseña);
            registroDatos.Parameters.AddWithValue("@estado", Registro.estado);
            registroDatos.Parameters.AddWithValue("@foto", Registro.foto);
            registroDatos.Parameters.AddWithValue("@idRol", Registro.idRol);


            int registro = registroDatos.ExecuteNonQuery();

            return registro > 0;
        }
        public List<ClRol> MtListarRol()
        {
            string consulta = "SELECT idRol, nombreRol FROM rol ORDER BY idRol";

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

            conexion.MtCerrarConexion();

            return listaRol;


        }
        public List<ClEmpleado> MtListarEmpleado()
        {

            string consulta = $"select * from empleado ";
            ClEmpleado plato = new ClEmpleado();

            ClConexion oConexion = new ClConexion();
            List<ClEmpleado> listaEmpleado = new List<ClEmpleado>();


            SqlCommand cmd = new SqlCommand(consulta, conexion.MtAbrirConexion());
            SqlDataReader dataReader = cmd.ExecuteReader();

            while (dataReader.Read())
            {
                ClEmpleado empleado = new ClEmpleado();
                listaEmpleado.Add(empleado);
                if (dataReader.IsDBNull(0))
                {
                    empleado.idEmpleado = 0;
                }
                else
                {
                    empleado.idEmpleado = dataReader.GetInt32(0);
                }

                if (dataReader.IsDBNull(1))
                {
                    empleado.nombre = "sin nombre";
                }
                else
                {
                    empleado.nombre = dataReader.GetString(1);
                }

                if (dataReader.IsDBNull(2))
                {
                    empleado.apellido = "sin apellido";
                }
                else
                {
                    empleado.apellido = dataReader.GetString(2);
                }
                if (dataReader.IsDBNull(3))
                {
                    empleado.documento = "sin documento";
                }
                else
                {
                    empleado.documento = dataReader.GetString(3);
                }
                if (dataReader.IsDBNull(4))
                {
                    empleado.telefono = "sin telefono";
                }
                else
                {
                    empleado.telefono = dataReader.GetString(3);
                }
                if (dataReader.IsDBNull(4))
                {
                    empleado.email = "sin email";
                }
                else
                {
                    empleado.email = dataReader.GetString(3);
                }
                if (dataReader.IsDBNull(0))
                {
                    empleado.estado = 0;
                }
                else
                {
                    empleado.estado = dataReader.GetInt32(0);
                }
                if (dataReader.IsDBNull(4))
                {
                    empleado.foto = "/Vista/platos/NoImagen.jpg";
                }
                else
                {
                    empleado.foto = dataReader.GetString(4);
                }


            }

            dataReader.Close();
            oConexion.MtCerrarConexion();
            return listaEmpleado;
        }
        public int MtEditarEmpleado(ClEmpleado empleado)
        {
            string consulta = $"update empleado set nombre = @nombre,apellido = @apellido,documento = @documento,telefono = @telefono,email = @email,estado = @estado,foto = @foto where idEmpleado= @idEmpleado";
            SqlCommand cmd = new SqlCommand(consulta, conexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idEmpleado", empleado.idEmpleado);
            cmd.Parameters.AddWithValue("@nombre", empleado.nombre);
            cmd.Parameters.AddWithValue("@apellido", empleado.apellido);
            cmd.Parameters.AddWithValue("@documento", empleado.documento);
            cmd.Parameters.AddWithValue("@telefono", empleado.telefono);
            cmd.Parameters.AddWithValue("@email", empleado.email);
            cmd.Parameters.AddWithValue("@estado", empleado.estado);
            cmd.Parameters.AddWithValue("@foto", empleado.foto);

            int resultado = cmd.ExecuteNonQuery();
            conexion.MtCerrarConexion();
            if (resultado > 0)
            {
                return resultado;
            }
            else
            {
                return 0;
            }
        }
        public int MtEliminarEmpleado(ClEmpleado empleado)
        {
            string consulta = $"delete from empleado where empleado.idEmpleado=@idEmpleado ";
            SqlCommand cmd = new SqlCommand(consulta, conexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idEmpleado", empleado.idEmpleado);
            int resultado = cmd.ExecuteNonQuery();
            conexion.MtCerrarConexion();
            if (resultado > 0)
            {
                return resultado;
            }
            else
            {
                return 0;
            }
        }


    }


}