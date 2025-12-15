using AppRestoSoft.Modelo;
using AppRestoSoft.Vista;
using Microsoft.AspNetCore.Identity;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClReservaD
    {
        public ClConexion oconex = new ClConexion();
        public int MtEvaluarFecha(DateTime fechaDada)
        {
            DateTime fechaActual = DateTime.Now;

            if (fechaDada < fechaActual)
            {
                return -3;
            }
            else
            {
                return 0;
            }
        }

        public int MtRegistrarReserva(ClReserva reserva)
        {
            bool reservado = MtValidarReserva(reserva.fecha, reserva.hora, reserva.idMesa);
            if (reservado == true)
            {
                return -1;
            }
            int fechaAntigua = MtEvaluarFecha(Convert.ToDateTime(reserva.fecha));
            if (fechaAntigua == -3)
            {
                return -3;
            }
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
        public bool MtValidarReserva(string fecha, TimeSpan hora, int idMesa)
        {
            bool existe = false;

            string consulta = "select count(*) from reserva where fecha = @fecha and hora between @horaInicio AND @horaFin and idMesa = @mesa";

            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@fecha", fecha);


            TimeSpan horaInicio = hora.Add(TimeSpan.FromMinutes(-15));
            TimeSpan horaFin = hora.Add(TimeSpan.FromMinutes(15));

            cmd.Parameters.AddWithValue("@horaInicio", horaInicio);
            cmd.Parameters.AddWithValue("@horaFin", horaFin);
            cmd.Parameters.AddWithValue("@mesa", idMesa);

            int total = Convert.ToInt32(cmd.ExecuteScalar());

            if (total > 0)
            {
                existe = true;
            }

            oconex.MtCerrarConexion();
            return existe;
        }

        public List<ClReserva> MtListarReservas(int idCliente)
        {
            List<ClReserva> listarReservas = new List<ClReserva>();
            List<ClReserva> reservasEnRango = new List<ClReserva>();

            string consulta = "select reserva.fecha,reserva.hora,reserva.idCliente, reserva.idMesa,mesa.capacidad,reserva.idReserva from reserva inner join mesa on reserva.idMesa = mesa.idMesa where reserva.idCliente = @idCliente";

            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idCliente", idCliente);
            SqlDataReader dataReader = cmd.ExecuteReader();
            while (dataReader.Read())
            {
                ClReserva reserva = new ClReserva();
                listarReservas.Add(reserva);
                reserva.fecha = dataReader.GetDateTime(0).ToString("yyyy-MM-dd");
                reserva.hora = dataReader.GetTimeSpan(1);
                reserva.idCliente = dataReader.IsDBNull(2) ? 0 : dataReader.GetInt32(2);
                reserva.idMesa = dataReader.IsDBNull(3) ? 0 : dataReader.GetInt32(3);
                reserva.capacidad = dataReader.IsDBNull(4) ? 0 : dataReader.GetInt32(4);
                reserva.idReserva = dataReader.IsDBNull(5) ? 0 : dataReader.GetInt32(5);



                DateTime fechaReserva = DateTime.Parse(reserva.fecha);
                DateTime fechaHoraReserva = fechaReserva.Add(reserva.hora);


                DateTime ahora = DateTime.Now;


                DateTime rangoInicio = fechaHoraReserva.AddMinutes(-15);
                DateTime rangoFin = fechaHoraReserva.AddMinutes(15);


                if (ahora >= rangoInicio && ahora <= rangoFin)
                {
                    reservasEnRango.Add(reserva);
                }

                foreach (ClReserva r in reservasEnRango)
                {
                    MtActualizarEstadoMesas(r.idMesa);
                }



            }
            dataReader.Close();
            oconex.MtCerrarConexion();
            return listarReservas;
        }
        public int MtActualizarEstadoMesas(int idMesa)
        {
            string consulta = $"update mesa  set estado = @estado where idMesa= @idMesa";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idMesa", idMesa);
            cmd.Parameters.AddWithValue("@estado", 0);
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

        public int MtEditarReserva(ClReserva reserva)
        {
            bool reservado = MtValidarReserva(reserva.fecha, reserva.hora, reserva.idMesa);
            if (reservado == true)
            {
                return -1;
            }
            int fechaAntigua = MtEvaluarFecha(Convert.ToDateTime(reserva.fecha));
            if (fechaAntigua == -3)
            {
                return -3;
            }
            string consulta = $"update reserva set fecha = @fecha,hora= @hora,idMesa= @idMesa where idReserva= @idReserva";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@fecha", reserva.fecha);
            cmd.Parameters.AddWithValue("@hora", reserva.hora);
            cmd.Parameters.AddWithValue("@idMesa", reserva.idMesa);
            cmd.Parameters.AddWithValue("@idReserva", reserva.idReserva);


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

        public int MtEliminarReservaD(int idReserva)
        {
            string consulta = $"delete from reserva where reserva.idReserva=@idReserva ";
            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idReserva", idReserva);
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
        public ClCliente MtTraerClientePorReserva(int idReserva)
        {
            ClCliente oCliente = null;

            string consulta = $"select * from cliente as c inner join reserva as r on c.idCliente = r.idCliente where r.idReserva = @idReserva";

            SqlCommand cmd = new SqlCommand(consulta, oconex.MtAbrirConexion());
            cmd.Parameters.AddWithValue("@idReserva", idReserva);

            SqlDataAdapter adaptador = new SqlDataAdapter(cmd);

            DataTable tblDatos = new DataTable();
            adaptador.Fill(tblDatos);
            if (tblDatos.Rows.Count > 0)
            {


                oCliente = new ClCliente();
                oCliente.idCliente = int.Parse(tblDatos.Rows[0]["idCliente"].ToString());
                oCliente.nombre = tblDatos.Rows[0]["nombre"].ToString();
                oCliente.apellido = tblDatos.Rows[0]["apellido"].ToString();
                oCliente.telefono = tblDatos.Rows[0]["telefono"].ToString();
                oCliente.email = tblDatos.Rows[0]["email"].ToString();

                oCliente.contraseña = null;



            }
            return oCliente;
        }


    }



}