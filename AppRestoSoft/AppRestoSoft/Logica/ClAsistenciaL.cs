using asistenciaN.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace asistenciaN.Logica
{
    public class ClAsistenciaL
    {
        ClEmpleadoD datosEmpleado = new ClEmpleadoD();
        ClAsistenciaD datosAsistencia = new ClAsistenciaD();

        public string RegistrarEntrada(string documento)
        {
            var empleado = datosEmpleado.ObtenerEmpleadoPorDocumento(documento);
            if (empleado == null)
                return "Empleado no encontrado";

            int idAsistencia = datosAsistencia.ObtenerAsistenciaHoy(empleado.idEmpleado);

            if (idAsistencia == 0)
                idAsistencia = datosAsistencia.CrearAsistencia(empleado.idEmpleado);

            datosAsistencia.RegistrarEntrada(idAsistencia);

            return "Entrada registrada correctamente";
        }

        public string RegistrarSalida(string documento)
        {
            var empleado = datosEmpleado.ObtenerEmpleadoPorDocumento(documento);
            if (empleado == null)
                return "Empleado no encontrado";

            int idAsistencia = datosAsistencia.ObtenerAsistenciaHoy(empleado.idEmpleado);
            if (idAsistencia == 0)
                return "No hay una entrada registrada";

            bool ok = datosAsistencia.RegistrarSalida(idAsistencia);
            if (!ok)
                return "La salida ya estaba registrada";

            return "Salida registrada correctamente";
        }
    }
}