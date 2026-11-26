using System;
using System.Web.UI;

namespace Vistas.Administrador
{
    public partial class InicioAdmin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null ||
                Session["IdMedicoDemo"] != null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
            }
        }
    }
}
