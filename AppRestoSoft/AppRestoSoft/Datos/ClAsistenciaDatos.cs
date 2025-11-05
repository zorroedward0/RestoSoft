using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClAsistenciaDatos
    {

        public int RegistrarAsistencia(ClAsistenciaM a)
        {
            string sql = @"Insert into Asistencia (fechaInicio,fechaFin,idEmpleado)output inserted.idAsistencia Values(@Inicio,@Fin,@Empleado)";

            ClConexion con = new ClConexion();
            SqlConnection cn = con.MtAbrirConexion();
            SqlCommand cmd = new SqlCommand(sql, cn);

            cmd.Parameters.AddWithValue("@Inicio", a.fechaInicio);
            cmd.Parameters.AddWithValue("@Fin", a.fechaFin);
            cmd.Parameters.AddWithValue("@Empleado", a.idEmpleado);

            
            int idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
            con.MtCerrarConexion();

            return idGenerado;
        }
    }
}