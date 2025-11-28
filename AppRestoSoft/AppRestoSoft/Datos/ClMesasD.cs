using AppRestoSoft.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClMesasD
    {

        public List<ClMesa> MtCargarMesas()
        {
            ClConexion oConex = new ClConexion();
            List<ClMesa> listarMesas = new List<ClMesa>();
            string consulta = "select numeroMesa,capacidad,estado from mesa ";

            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, oConex.MtAbrirConexion());

            DataTable tablaMesas = new DataTable();
            adaptador.Fill(tablaMesas);

            foreach (DataRow recorrer in tablaMesas.Rows)
            {
                ClMesa oMesas = new ClMesa();
                oMesas.numeroMesa = int.Parse(recorrer["numeroMesa"].ToString());
                oMesas.capacidad = int.Parse(recorrer["capacidad"].ToString());
                oMesas.estado = int.Parse(recorrer["estado"].ToString());


                listarMesas.Add(oMesas);
            }
            return listarMesas;

        }
        public void MtEstadoMesas(ClMesa mesa)
        {
            ClConexion oConex = new ClConexion();

            string consulta = "update mesa set estado = @estado where numeroMesa = @numeroMesa ";

            SqlCommand cmd = new SqlCommand(consulta, oConex.MtAbrirConexion());

            cmd.Parameters.AddWithValue("@estado", mesa.estado);
            cmd.Parameters.AddWithValue("@numeroMesa", mesa.numeroMesa);
            cmd.ExecuteNonQuery();
            oConex.MtCerrarConexion();
        }

        public List<ClMesa> MtInfoEstadoMesas(int numeroMesa)
        {
            ClConexion oConex = new ClConexion();
            List<ClMesa> listarEstadosMesas = new List<ClMesa>();

            string consulta = "select * from mesa where numeroMesa = @numeroMesa";

            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, oConex.MtAbrirConexion());
            adaptador.SelectCommand.Parameters.AddWithValue("@numeroMesa", numeroMesa);

            DataTable tablaMesas = new DataTable();
            adaptador.Fill(tablaMesas);

            foreach (DataRow recorrer in tablaMesas.Rows)
            {
                ClMesa oMesas = new ClMesa();
                oMesas.idMesa = int.Parse(recorrer["idMesa"].ToString());
                oMesas.numeroMesa = int.Parse(recorrer["numeroMesa"].ToString());
                oMesas.capacidad = int.Parse(recorrer["capacidad"].ToString());
                oMesas.estado = int.Parse(recorrer["estado"].ToString());


                listarEstadosMesas.Add(oMesas);
            }
            return listarEstadosMesas;
        } 


    }
}