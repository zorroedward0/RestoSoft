using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Modelo
{
    public class ClReserva
    {
    public DateTime fecha {  get; set; }
    public TimeSpan hora {  get; set; }
    public int idCliente { get; set; }
    public int idMesa { get; set; }
    }
}