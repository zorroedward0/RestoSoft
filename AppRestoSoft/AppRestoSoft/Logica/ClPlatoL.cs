using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClPlatoL
    {

        public List<ClPlato> MtListarPlatoEspecialL()
        {
       
            ClPlatoD objCursoD = new ClPlatoD();
            List<ClPlato> listaPlatos = objCursoD.MtListarPlatosEspeciales();

            return listaPlatos;

           
        }

    }
}