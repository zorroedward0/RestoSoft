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
        public List<ClPlato> MtListarPlatoL()
        {

            ClPlatoD objCursoD = new ClPlatoD();
            List<ClPlato> listaPlatos = objCursoD.MtListarPlatos();

            return listaPlatos;


        }
        public void MtRegitrarPlatoL(ClPlato plato)
        {
            ClPlato objPlato = new ClPlato();
            objPlato = plato;
            ClPlatoD oPlatoD = new ClPlatoD();
            oPlatoD.MtRegistrarPlato(objPlato);

        }
        public void MtEliminarPlatoL(ClPlato plato)
        {
            ClPlato objPlato = new ClPlato();
            objPlato = plato;
            ClPlatoD oPlatoD = new ClPlatoD();
            oPlatoD.MtEliminarPlato(objPlato);
        }

        public void MtEditarPlatoL(ClPlato plato)
        {
            ClPlato objPlato = new ClPlato();
            objPlato = plato;
            ClPlatoD oPlatoD = new ClPlatoD();
            oPlatoD.MtEditarPlato(objPlato);
        }
    }
}