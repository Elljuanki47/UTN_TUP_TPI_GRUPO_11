using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Clear();
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string usuario = txtUsuario.Text.Trim().ToLowerInvariant();
            string clave = txtContrasenia.Text;

            if (clave != "demo" ||
                (usuario != "medico1" && usuario != "medico2" && usuario != "admin"))
            {
                lblErrorIngreso.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            Session.Clear();

            if (usuario == "admin")
            {
                Session["Usuario"] = "Administrador de prueba";
                Response.Redirect("~/Administrador/InicioAdmin.aspx");
                return;
            }

            Session["IdMedicoDemo"] = usuario;
            Session["Usuario"] = usuario == "medico1" ? "Dra. López" : "Dr. García";
            Response.Redirect("~/Medico/InicioMedico.aspx");
        }
    }
    
}