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

        public int ObtenerAsistenciaHoy(string documento)
        {

            string sql = @"
            SELECT TOP 1 a.idAsistencia FROM asistencia a INNER JOIN empleado e ON a.idEmpleado = e.idEmpleado
            WHERE e.documento = @documento AND a.dia = CONVERT(date, GETDATE()) AND a.horaSalida IS NULL
            ORDER BY a.horaLlegada DESC";

            SqlCommand cmd = new SqlCommand(sql, conexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@documento", documento);

            object result = cmd.ExecuteScalar();
            conexion.MtCerrarConexion();

            if (result == null)
                return 0;
            else
                return Convert.ToInt32(result);

        }

        public int CrearAsistencia(string documento)
        {

            string sql = @"INSERT INTO asistencia (dia, horaLlegada, idEmpleado) OUTPUT INSERTED.idAsistencia SELECT CONVERT(date, GETDATE()),
            CONVERT(time, GETDATE()),idEmpleado FROM empleado WHERE documento = @documento";

            SqlCommand cmd = new SqlCommand(sql, conexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@documento", documento);
            int num = Convert.ToInt32(cmd.ExecuteScalar());
            conexion.MtCerrarConexion();
            return num;

        }

        public int RegistrarEntrada(string documento)
        {

            string sql = @"INSERT INTO Asistencia (dia, horaLlegada, idEmpleado) OUTPUT INSERTED.idAsistencia VALUES (CONVERT(date, GETDATE()),
            CONVERT(time, GETDATE()), (SELECT idEmpleado FROM empleado WHERE documento = @documento))";

            SqlCommand cmd = new SqlCommand(sql, conexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@documento", documento);
            int num = Convert.ToInt32(cmd.ExecuteScalar());
            conexion.MtCerrarConexion();
            return num;

        }

        public bool RegistrarSalida(string documento)
        {

            string sql = @"UPDATE A SET a.horaSalida = CONVERT(time, GETDATE()) FROM asistencia a INNER JOIN empleado e ON a.idEmpleado = e.idEmpleado
            WHERE e.documento = @documento AND a.dia = CONVERT(date, GETDATE()) AND a.horaSalida IS NULL";

            SqlCommand cmd = new SqlCommand(sql, conexion.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@documento", documento);
            bool result = cmd.ExecuteNonQuery() > 0;
            conexion.MtCerrarConexion();
            return result;

        }
    }
    
}