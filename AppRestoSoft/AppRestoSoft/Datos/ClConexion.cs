using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;

namespace AppRestoSoft.Datos
{
    public class ClConexion
    {
        //SqlConnection oConex = new SqlConnection("Data Source=JEYCOM;Initial Catalog=dbRestosoftN;User ID=proyecto;Password=jhon;");
        //Data Source = JULIAN\SQLEXPRESS;Initial Catalog = dbRestosoftN; Integrated Security = True;
        SqlConnection oConex = new SqlConnection("Data Source=RestoSoft.mssql.somee.com;Initial Catalog=RestoSoft;User ID=Edwardz99_SQLLogin_1;Password=i5t75zwp7a;Encrypt=False;");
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