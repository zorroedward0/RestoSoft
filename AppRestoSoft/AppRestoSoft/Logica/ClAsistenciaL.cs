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

            int idAsistencia = datosAsistencia.ObtenerAsistenciaHoy(documento);

            if (idAsistencia == 0)
                idAsistencia = datosAsistencia.CrearAsistencia(documento);

            datosAsistencia.RegistrarEntrada(documento);

            return "Entrada registrada correctamente";
        }

        public string RegistrarSalida(string documento)
        {
            var empleado = datosEmpleado.ObtenerEmpleadoPorDocumento(documento);
            if (empleado == null)
                return "Empleadousing asistenciaN.Datos;\r\nusing System;\r\nusing System.Collections.Generic;\r\nusing System.Linq;\r\nusing System.Web;\r\n\r\nnamespace asistenciaN.Logica\r\n{\r\n    public class ClAsistenciaL\r\n    {\r\n        ClEmpleadoD datosEmpleado = new ClEmpleadoD();\r\n        ClAsistenciaD datosAsistencia = new ClAsistenciaD();\r\n\r\n        public string RegistrarEntrada(string documento)\r\n        {\r\n            var empleado = datosEmpleado.ObtenerEmpleadoPorDocumento(documento);\r\n            if (empleado == null)\r\n                return \"Empleado no encontrado\";\r\n\r\n            int idAsistencia = datosAsistencia.ObtenerAsistenciaHoy(empleado.idEmpleado);\r\n\r\n            if (idAsistencia == 0)\r\n                idAsistencia = datosAsistencia.CrearAsistencia(empleado.idEmpleado);\r\n\r\n            datosAsistencia.RegistrarEntrada(idAsistencia);\r\n\r\n            return \"Entrada registrada correctamente\";\r\n        }\r\n\r\n        public string RegistrarSalida(string documento)\r\n        {\r\n            var empleado = datosEmpleado.ObtenerEmpleadoPorDocumento(documento);\r\n            if (empleado == null)\r\n                return \"Empleado no encontrado\";\r\n\r\n            int idAsistencia = datosAsistencia.ObtenerAsistenciaHoy(empleado.idEmpleado);\r\n            if (idAsistencia == 0)\r\n                return \"No hay una entrada registrada\";\r\n\r\n            bool ok = datosAsistencia.RegistrarSalida(idAsistencia);\r\n            if (!ok)\r\n                return \"La salida ya estaba registrada\";\r\n\r\n            return \"Salida registrada correctamente\";\r\n        }\r\n    }\r\n} no encontrado";

            int idAsistencia = datosAsistencia.ObtenerAsistenciaHoy(documento);
            if (idAsistencia == 0)
                return "No hay una entrada registrada";

            bool ok = datosAsistencia.RegistrarSalida(documento);
            if (!ok)
                return "La salida ya estaba registrada";

            return "Salida registrada correctamente";
        }
    }
}