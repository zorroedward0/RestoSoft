using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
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
    }
}