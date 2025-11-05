using AppRestoSoft.Modelo;
using System;
using System.Data.SqlClient;

namespace AppRestoSoft.Datos
{
    public class ClAsistenciaDiaD
    {
        public int RegistrarMarcarje(ClAsistenciaDia marcaje)
        {
            string sql = @"INSERT INTO asistenciaDia (dia, horaLlegada, idAsistencia)
                           OUTPUT INSERTED.idAsistenciaDia
                           VALUES (@Dia, @Llegada, @idAsistencia)";

            ClConexion con = new ClConexion();
            SqlConnection cn = con.MtAbrirConexion();
            SqlCommand cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@Dia", marcaje.dia); // debe ser string o Date segun BD
            cmd.Parameters.AddWithValue("@Llegada", marcaje.horaLlegada);
            cmd.Parameters.AddWithValue("@idAsistencia", marcaje.idAsistencia);

            int idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
            con.MtCerrarConexion();

            return idGenerado;
        }

        public bool ActualizarSalida(int idAsistenciaDia, TimeSpan horaSalida)
        {
            string sql = @"UPDATE asistenciaDia 
                           SET horaSalida = @Salida 
                           WHERE idAsistenciaDia = @IdDia";

            ClConexion con = new ClConexion();
            SqlConnection cn = con.MtAbrirConexion();
            SqlCommand cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@Salida", horaSalida);
            cmd.Parameters.AddWithValue("@IdDia", idAsistenciaDia);

            int filasAfectadas = cmd.ExecuteNonQuery();
            con.MtCerrarConexion();

            return filasAfectadas > 0;
        }
    }
}
