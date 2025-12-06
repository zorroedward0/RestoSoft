using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClReservaD
    {
        public ClConexion oconex = new ClConexion();

        public int MtRegistrarReserva(ClReserva reserva)
        {

            string consulta = "insert into reserva (fecha,hora,idCliente,idMesa) values (@fecha,@hora,@idCliente,@idMesa)";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@fecha", reserva.fecha);
            cmd.Parameters.AddWithValue("@hora", reserva.hora);
            cmd.Parameters.AddWithValue("@idCliente", reserva.idCliente);
            cmd.Parameters.AddWithValue("@idMesa", reserva.idMesa);
          

            int resultado = cmd.ExecuteNonQuery();
            oconex.MtCerrarConexion();
            if (resultado > 0)
            {
                return resultado;
            }
            else
            {
                return 0;
            }

        }
        public List<ClReserva> MtListarReservas(int idCliente)
        {
            List<ClReserva> listarReservas = new List<ClReserva>();
               
            string consulta = "select reserva.fecha,reserva.hora,reserva.idCliente, reserva.idMesa from reserva where idCliente = @idCliente";

            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idCliente", idCliente);
            SqlDataReader dataReader = cmd.ExecuteReader();
            while (dataReader.Read())
            {
                ClReserva reserva = new ClReserva();
                listarReservas.Add(reserva);
                reserva.fecha = dataReader.GetDateTime(0);
                reserva.hora = dataReader.GetTimeSpan(1);
                reserva.idCliente = dataReader.IsDBNull(2) ? 0 : dataReader.GetInt32(2);
                reserva.idMesa = dataReader.IsDBNull(3) ? 0 : dataReader.GetInt32(3);
                
            }
            dataReader.Close();
            oconex.MtCerrarConexion();
            return listarReservas;
        }

    }
}