using System;
using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;

namespace AppRestoSoft.Logica
{
    public class ClAsistenciaLogica
    {
        private readonly ClAsistencia datos;

        public ClAsistenciaLogica()
        {
            datos = new ClAsistencia();
        }

        public string ProcesarMarcaje(int idEmpleado, DateTime horaActual)
        {
            int idAsistenciaActivo = datos.ObtenerIdAsistenciaActivo(idEmpleado, horaActual);

            if (idAsistenciaActivo == 0)
                return "Error: No se encontró un periodo de asistencia activo.";

            string diaString = horaActual.ToString("yyyy-MM-dd");
            TimeSpan horaMarcaje = horaActual.TimeOfDay;

            ClAsistenciaDia marcajeActual = datos.ObtenerMarcajeDia(idAsistenciaActivo, diaString);

            if (marcajeActual == null)
            {
                ClAsistenciaDia nuevaEntrada = new ClAsistenciaDia
                {
                    dia = diaString,
                    horaLlegada = horaMarcaje,
                    idAsistencia = idAsistenciaActivo
                };

                int newId = datos.InsertarEntrada(nuevaEntrada);
                return (newId > 0) ? $"✅ Entrada registrada: {horaActual.ToShortTimeString()}"
                                   : "❌ Error al registrar la entrada.";
            }
            else if (marcajeActual.horaSalida == default(TimeSpan))
            {
                bool success = datos.ActualizarSalida(marcajeActual.idAsistenciaDia, horaMarcaje);
                return success ? $"✅ Salida registrada: {horaActual.ToShortTimeString()}"
                               : "❌ Error al registrar la salida.";
            }
            else
            {
                return "⚠ Ya se registró entrada y salida hoy.";
            }
        }
    }
}
