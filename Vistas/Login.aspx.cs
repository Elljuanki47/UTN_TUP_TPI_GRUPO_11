using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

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

            NegocioUsuario negocio = new NegocioUsuario();
            Usuario usuario;

            try
            {
                usuario = negocio.ValidarUsuario(txtUsuario.Text, txtContrasenia.Text);
            }
            catch (Exception)
            {
                lblErrorIngreso.Text = "No se pudo conectar con la base de datos.";
                return;
            }

            if (usuario == null)
            {
                lblErrorIngreso.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            Session.Clear();
            Session["Usuario"] = usuario.NombreMostrar;
            Session["TipoUsuario"] = usuario.Tipo_Usuario;

            if (usuario.Tipo_Usuario == "Administrador")
            {
                Response.Redirect("~/Administrador/InicioAdmin.aspx");
                return;
            }

            Session["IdMedico"] = usuario.ID_Medico;
            Session["IdMedicoDemo"] = usuario.Nombre_Usuario; 
            Response.Redirect("~/Medico/InicioMedico.aspx");
        }
    }
}