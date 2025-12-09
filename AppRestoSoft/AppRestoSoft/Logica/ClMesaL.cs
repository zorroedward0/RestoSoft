using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClMesaL
    {
        public List<ClMesa> MtListarMesasL()
        {
            ClMesasD oMesas = new ClMesasD();
            List<ClMesa> listaMesas = oMesas.MtCargarMesas();
            return listaMesas;
        }
    }
}