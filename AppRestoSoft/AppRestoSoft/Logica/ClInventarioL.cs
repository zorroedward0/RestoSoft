using gestionInventario.Datos;
using gestionInventario.Logica;
using gestionInventario.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace gestionInventario.Logica
{
    public class ClInventarioL
    {


        ClInsumoD objInsumoD = new ClInsumoD();
        ClInventarioDetalleD objDetalleD = new ClInventarioDetalleD();

        public bool MtEntradaInventario(int idInsumo, decimal cantidad, int idInventario)
        {
            decimal stockActual = objInsumoD.MtObtenerStockActual(idInsumo);
            decimal nuevoStock = stockActual + cantidad;

            objInsumoD.MtActualizarStock(idInsumo, nuevoStock);

            ClInventarioDetalle det = new ClInventarioDetalle
            {
                idInventario = idInventario,
                idInsumo = idInsumo,
                cantidad = cantidad,
                tipoMovimiento = "ENTRADA"
            };

            objDetalleD.RegistrarMovimiento(det);
            return true;
        }

        public bool MtSalidaInventario(int idInsumo, decimal cantidad, int idInventario)
        {
            decimal stockActual = objInsumoD.MtObtenerStockActual(idInsumo);

            if (cantidad > stockActual)
                return false;

            decimal nuevoStock = stockActual - cantidad;

            objInsumoD.MtActualizarStock(idInsumo, nuevoStock);

            ClInventarioDetalle det = new ClInventarioDetalle
            {
                idInventario = idInventario,
                idInsumo = idInsumo,
                cantidad = cantidad,
                tipoMovimiento = "SALIDA"
            };

            objDetalleD.RegistrarMovimiento(det);
            return true;
        }

        public bool MtAjusteInventario(int idInsumo, decimal nuevoStock, int idInventario)
        {
            objInsumoD.MtActualizarStock(idInsumo, nuevoStock);

            ClInventarioDetalle det = new ClInventarioDetalle
            {
                idInventario = idInventario,
                idInsumo = idInsumo,
                cantidad = nuevoStock,
                tipoMovimiento = "AJUSTE"
            };

            objDetalleD.RegistrarMovimiento(det);
            return true;
        }

       
        public bool MtStockEstaBajo(int idInsumo)
        {
            decimal stockActual = objInsumoD.MtObtenerStockActual(idInsumo);
            decimal stockMinimo = objInsumoD.MtObtenerStockActual(idInsumo);

            return stockActual <= stockMinimo;
        }
        public List<ClInsumo> MtObtenerTodosLosInsumos()
        {
            return objInsumoD.MtListarInsumos();
        }
        

    }
}
