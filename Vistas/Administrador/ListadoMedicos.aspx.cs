
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;

namespace Vistas.Administrador
{
    public partial class ListadoMedicos : System.Web.UI.Page
    {
        NegocioMedico negocio = new NegocioMedico();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
                }

                CargarEspecialidades();
                CargarMedicos();
            }
        }

        protected DataTable ObtenerMedicos()
        {
            return negocio.getTabla();
        }

        private void CargarEspecialidades()
        {
            ddlEspecialidad.DataSource = negocio.getTablaEspecialidades();
            ddlEspecialidad.DataTextField = "Nombre_Especialidad";
            ddlEspecialidad.DataValueField = "ID_Especialidad";
            ddlEspecialidad.DataBind();

            ddlEspecialidad.Items.Insert(0, new ListItem("Todas", "0"));
        }

        protected void CargarMedicos()
        {
            DataTable dt = ObtenerMedicos();

            string dni = txtDniBuscar.Text.Trim();
            string filtro = "";

            if (dni != "")
            {
                filtro = "Convert(DNI, 'System.String') LIKE '%"
                    + dni.Replace("'", "''") + "%'";
            }

            if (ddlEspecialidad.SelectedValue != "0")
            {
                if (filtro != "")
                {
                    filtro += " AND ";
                }

                filtro += "ID_Especialidad = "
                    + Convert.ToInt32(ddlEspecialidad.SelectedValue);
            }

            DataView vista = new DataView(dt);
            vista.RowFilter = filtro;

            gvMedicos.DataSource = vista;
            gvMedicos.DataBind();

            if (vista.Count == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se encontraron médicos.";
            }
            else
            {
                lblMensaje.Text = "";
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            gvMedicos.PageIndex = 0;
            CargarMedicos();
        }

        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtDniBuscar.Text = "";
            ddlEspecialidad.SelectedIndex = 0;
            gvMedicos.PageIndex = 0;

            CargarMedicos();
        }

        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvMedicos.PageIndex = 0;
            CargarMedicos();
        }

        protected void gvMedicos_PageIndexChanging(
            object sender, GridViewPageEventArgs e)
        {
            gvMedicos.PageIndex = e.NewPageIndex;
            CargarMedicos();
        }

        protected void gvMedicos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ModificarMedico")
            {
                string idMedico = e.CommandArgument.ToString();

                Session["IdMedicoModificar"] = idMedico;

                Response.Redirect("~/Administrador/ModificarMedico.aspx");
            }
            else if (e.CommandName == "EliminarMedico")
            {
                int idMedico = Convert.ToInt32(e.CommandArgument);
                int filasAfectadas;

                try
                {
                    filasAfectadas = negocio.bajaMedico(idMedico);
                }
                catch (Exception)
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "No se pudo eliminar el medico";
                    return;
                }

                if (filasAfectadas > 0)
                {
                    if (gvMedicos.Rows.Count == 1 && gvMedicos.PageIndex > 0)
                    {
                        gvMedicos.PageIndex--;
                    }

                    CargarMedicos();

                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "Medico eliminado correctamente.";
                }
                else
                {
                    CargarMedicos();

                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "El moedico no existe o ya fue eliminado.";
                }
            }
        }
    }
}
