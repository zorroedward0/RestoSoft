using gestionInventario.Datos;
using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace gestionInventario.Logica
{
    public class ClInsumoL
    {
        public List<ClInsumo> MtListarInsumosL()
        {
            ClInsumoD objInsumoD = new ClInsumoD();
            List<ClInsumo> listaInsumos = objInsumoD.MtListarInsumos();

            return listaInsumos;
        }


        public void MtRegistrarInsumoL(ClInsumo insumo)
        {
            ClInsumo objInsumo = new ClInsumo();
            objInsumo = insumo;

            ClInsumoD oInsumoD = new ClInsumoD();
            oInsumoD.MtRegistrarInsumo(objInsumo);
        }

   
        public void MtEliminarInsumoL(ClInsumo insumo)
        {
            ClInsumo objInsumo = new ClInsumo();
            objInsumo = insumo;

            ClInsumoD oInsumoD = new ClInsumoD();
            oInsumoD.MtEliminarInsumo(objInsumo);
        }

        
        public void MtEditarInsumoL(ClInsumo insumo)
        {
            ClInsumo objInsumo = new ClInsumo();
            objInsumo = insumo;

            ClInsumoD oInsumoD = new ClInsumoD();
            oInsumoD.MtEditarInsumo(objInsumo);
        }
    }
}