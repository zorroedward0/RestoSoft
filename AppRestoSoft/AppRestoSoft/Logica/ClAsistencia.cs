using AppRestoSoft.Modelo;
using System;
using System.Data;
using System.Data.SqlClient;
using AppRestoSoft.Datos;

namespace AppRestoSoft.Datos
{
    public class ClAsistencia
    {
       
        public int ObtenerIdAsistenciaActivo(int idEmpleado, DateTime ahora)
        {
            string sql = @"SELECT TOP 1 idAsistencia 
                           FROM Asistencia
                           WHERE idEmpleado = @Empleado
                             AND fechaInicio <= @Now
                             AND fechaFin >= @Now";

            int resultado = 0;
            ClConexion con = new ClConexion();
            using (SqlConnection cn = con.MtAbrirConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@Empleado", idEmpleado);
                cmd.Parameters.AddWithValue("@Now", ahora);
                var value = cmd.ExecuteScalar();
                if (value != null && value != DBNull.Value)
                    resultado = Convert.ToInt32(value);
            }
            con.MtCerrarConexion();
            return resultado;
        }

    
        public ClAsistenciaDia ObtenerMarcajeDia(int idAsistencia, string dia)
        {
            string sql = @"SELECT TOP 1 idAsistenciaDia, dia, horaLlegada, horaSalida, idAsistencia
                           FROM asistenciaDia
                           WHERE idAsistencia = @IdAsistencia
                             AND dia = @Dia";

            ClAsistenciaDia marcaje = null;
            ClConexion con = new ClConexion();
            using (SqlConnection cn = con.MtAbrirConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@IdAsistencia", idAsistencia);
                cmd.Parameters.AddWithValue("@Dia", dia);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        marcaje = new ClAsistenciaDia
                        {
                            idAsistenciaDia = dr["idAsistenciaDia"] != DBNull.Value ? Convert.ToInt32(dr["idAsistenciaDia"]) : 0,
                            dia = dr["dia"] != DBNull.Value ? dr["dia"].ToString() : null,
                    
                            horaLlegada = dr["horaLlegada"] != DBNull.Value ? (TimeSpan)dr["horaLlegada"] : default(TimeSpan),
                            horaSalida = dr["horaSalida"] != DBNull.Value ? (TimeSpan)dr["horaSalida"] : default(TimeSpan),
                            idAsistencia = dr["idAsistencia"] != DBNull.Value ? Convert.ToInt32(dr["idAsistencia"]) : 0
                        };
                    }
                }
            }
            con.MtCerrarConexion();
            return marcaje;
        }


        public int InsertarEntrada(ClAsistenciaDia marcaje)
        {
            string sql = @"INSERT INTO asistenciaDia (dia, horaLlegada, idAsistencia)
                           OUTPUT INSERTED.idAsistenciaDia
                           VALUES (@Dia, @Llegada, @IdAsistencia)";

            int idGenerado = 0;
            ClConexion con = new ClConexion();
            using (SqlConnection cn = con.MtAbrirConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@Dia", marcaje.dia);
                cmd.Parameters.AddWithValue("@Llegada", marcaje.horaLlegada);
                cmd.Parameters.AddWithValue("@IdAsistencia", marcaje.idAsistencia);

                var val = cmd.ExecuteScalar();
                if (val != null && val != DBNull.Value)
                    idGenerado = Convert.ToInt32(val);
            }
            con.MtCerrarConexion();
            return idGenerado;
        }

        public bool ActualizarSalida(int idAsistenciaDia, TimeSpan horaSalida)
        {
            string sql = @"UPDATE asistenciaDia
                           SET horaSalida = @Salida
                           WHERE idAsistenciaDia = @IdDia";

            int filas = 0;
            ClConexion con = new ClConexion();
            using (SqlConnection cn = con.MtAbrirConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@Salida", horaSalida);
                cmd.Parameters.AddWithValue("@IdDia", idAsistenciaDia);

                filas = cmd.ExecuteNonQuery();
            }
            con.MtCerrarConexion();
            return filas > 0;
        }


        public int RegistrarAsistencia(ClAsistenciaM a)
        {
            string sql = @"INSERT INTO Asistencia (fechaInicio, fechaFin, idEmpleado)
                           OUTPUT INSERTED.idAsistencia
                           VALUES (@Inicio, @Fin, @Empleado)";

            int idGenerado = 0;
            ClConexion con = new ClConexion();
            using (SqlConnection cn = con.MtAbrirConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@Inicio", a.fechaInicio);
                cmd.Parameters.AddWithValue("@Fin", a.fechaFin);
                cmd.Parameters.AddWithValue("@Empleado", a.idEmpleado);

                var val = cmd.ExecuteScalar();
                if (val != null && val != DBNull.Value)
                    idGenerado = Convert.ToInt32(val);
            }
            con.MtCerrarConexion();
            return idGenerado;
        }
    }
}
