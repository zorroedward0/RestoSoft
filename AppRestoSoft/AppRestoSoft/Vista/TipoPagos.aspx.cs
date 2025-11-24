using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AppRestoSoft.Vista
{
    public partial class TipoPagos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                int numeroMesa;
                if (int.TryParse(Request.QueryString["mesa"], out numeroMesa))
                {
                    hfNumeroMesa.Value = numeroMesa.ToString();

                    if (Request.QueryString["total"] != null)
                    {
                        hdnValorTotal.Value = Request.QueryString["total"];
                        Total.Value = Request.QueryString["total"];
                    }

                    if (Request.QueryString["idCliente"] != null)
                    {
                        IdCliente.Value = Request.QueryString["idCliente"];
                    }
                }

                labelTotal.InnerText = hdnValorTotal.Value;


            }
        }

    }
}