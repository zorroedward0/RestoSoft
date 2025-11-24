using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using AppRestoSoft.Datos;

namespace asistenciaN.Datos
{
    public class ClAsistenciaD
    {
        
        ClConexion conexion = new ClConexion();
        public int ObtenerAsistenciaHoy(int idEmpleado)
        {

            string sql = @"SELECT idAsistencia FROM Asistencia 
                           WHERE idEmpleado = @id AND fechaInicio = CONVERT(date, GETDATE())";

            SqlCommand cmd = new SqlCommand(sql, conexion.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@id", idEmpleado);

            object result = cmd.ExecuteScalar();
            int num = Convert.ToInt32(result);
         
            conexion.MtCerrarConexion();
            return num;

        }

        public int CrearAsistencia(int idEmpleado)
        {

            string sql = @"INSERT INTO Asistencia (fechaInicio, idEmpleado)
                           OUTPUT inserted.idAsistencia
                           VALUES (CONVERT(date, GETDATE()), @id)";

            SqlCommand cmd = new SqlCommand(sql, conexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@id", idEmpleado);
            int num = Convert.ToInt32(cmd.ExecuteScalar());
            conexion.MtCerrarConexion();
            return num;

        }

        public int RegistrarEntrada(int idAsistencia)
        {

            string sql = @"INSERT INTO AsistenciaDia (dia, horaLlegada, idAsistencia)
                           OUTPUT inserted.idAsistenciaDia
                           VALUES (CONVERT(nchar(10), GETDATE(), 23), CONVERT(time, GETDATE()), @id)";

            SqlCommand cmd = new SqlCommand(sql, conexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@id", idAsistencia);
            int num = Convert.ToInt32(cmd.ExecuteScalar());
            conexion.MtCerrarConexion();
            return num;

        }

        public bool RegistrarSalida(int idAsistencia)
        {

            string sql = @"UPDATE AsistenciaDia 
                           SET horaSalida = CONVERT(time, GETDATE())
                           WHERE idAsistencia = @id AND horaSalida IS NULL";

            SqlCommand cmd = new SqlCommand(sql, conexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@id", idAsistencia);
            
            bool result = cmd.ExecuteNonQuery() > 0;
            conexion.MtCerrarConexion();
            return result;

        }
    }
    
}