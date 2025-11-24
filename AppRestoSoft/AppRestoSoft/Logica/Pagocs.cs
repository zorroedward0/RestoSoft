using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class Pagocs
    {
        public string RegistroPago(string metodo, string montot)
        {
            if (string.IsNullOrWhiteSpace(metodo))
                return "Debe seleccionar un metodo de pago";
            if (!decimal.TryParse(montot, out decimal monto) || monto <= 0)
                return "El monto ingresado no es válido.";

            return $"Pago registrado correctamente: {metodo} por ${monto}";

        }
    }
}