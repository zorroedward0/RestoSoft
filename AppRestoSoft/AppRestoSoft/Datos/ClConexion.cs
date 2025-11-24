using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClConexion
    {
        SqlConnection oConex = new SqlConnection("Data Source=DESKTOP-9VCLAG1\\SQLEXPRESS;Initial Catalog=dbRestosoftN;Integrated Security=True;");
            //("Data Source=.;Initial Catalog=dbRestosoftN;Integrated Security=True;");
        //SqlConnection oConex = new SqlConnection("Data Source=EDUAR\\SQLEXPRESS;Initial Catalog=dbRestosoftN;Integrated Security=True;");

        public SqlConnection MtAbrirConexion()
        {
            oConex.Open();
            return oConex;
        }
        public void MtCerrarConexion()
        {
            oConex.Close();
        }
    }
}