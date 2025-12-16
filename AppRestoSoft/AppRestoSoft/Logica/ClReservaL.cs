using AppRestoSoft.Datos;
using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Logica
{
    public class ClReservaL
    {
        public List<ClReserva> MtListarReservasL(int idCliente)
        {
            ClReservaD oReserva = new ClReservaD();
            List<ClReserva> listaReservas = oReserva.MtListarReservas(idCliente);
            return listaReservas;
        }
        public List<ClReserva> MtListarReservasLa()
        {
            ClReservaD oReserva = new ClReservaD();
            List<ClReserva> listaReservas = oReserva.MtListarReservasA();
            return listaReservas;
        }
        public int MtEditarReservaL(ClReserva reserva)
        {
            ClReservaD oReservaD = new ClReservaD();
            ClReserva oReserva = reserva;
            int reservado = oReservaD.MtEditarReserva(oReserva);
            return reservado;
        }
        public int MtEditarReservaLa(ClReserva reserva)
        {
            ClReservaD oReservaD = new ClReservaD();
            ClReserva oReserva = reserva;
            int reservado = oReservaD.MtEditarReservaA(oReserva);
            return reservado;
        }
        public int MtRegistrarReservaL(ClReserva reserva)
        {
            ClReservaD oReservaD = new ClReservaD();
            ClReserva oReserva = reserva;
            int reservado = oReservaD.MtRegistrarReserva(oReserva);
            return reservado;
        }

        public int MtEliminarReservaL(int idReserva)
        {
            ClReservaD oReservaD = new ClReservaD();
            ClReserva oReserva = new ClReserva();
            oReserva.idReserva = idReserva;
           int resultado = oReservaD.MtEliminarReservaD(idReserva);
            return resultado;
        }
        public void MtCambiarEstadoL(int idReserva)
        {
            ClReservaD oReservaD = new ClReservaD();
            ClReserva oReserva = new ClReserva();
            oReserva.idReserva = idReserva;
            oReservaD.MtCambiarEstado(idReserva);
        }
        public ClCliente MtTraerClientePorReservaL(int idRerseva)
        {
            ClReservaD oReserva = new ClReservaD();
            ClCliente oCliente = new ClCliente();
            oCliente = oReserva.MtTraerClientePorReserva(idRerseva);
            return oCliente;

        }
    }
}