using Negocio;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador
{
    public partial class ListadoPacientes : System.Web.UI.Page
    {
        NegocioPaciente negocio = new NegocioPaciente();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
                }

                CargarPacientes();
            }
        }

        protected DataTable ObtenerPacientes()
        {
            return negocio.getTabla();
        }

        protected void CargarPacientes()
        {
            DataTable dt = ObtenerPacientes();

            string dni = txtDniBuscar.Text.Trim();
            string filtro = "";

            if (dni != "")
            {
                filtro = "Convert(DNI_Paciente, 'System.String') LIKE '%" + dni.Replace("'", "''") + "%'";
            }

            if (ddlFiltro.SelectedValue != "0")
            {
                if (filtro != "")
                {
                    filtro += " AND ";
                }

                filtro += "Nombre_Paciente = '" + ddlFiltro.SelectedItem.Text.Replace("'", "''") + "'";
            }

            DataView vista = new DataView(dt);
            vista.RowFilter = filtro;

            gvPacientes.DataSource = vista;
            gvPacientes.DataBind();

            if (vista.Count == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se encontraron pacientes.";
            }
            else
            {
                lblMensaje.Text = "";
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            gvPacientes.PageIndex = 0;
            CargarPacientes();
        }

        protected void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtDniBuscar.Text = "";
            ddlFiltro.SelectedIndex = 0;
            gvPacientes.PageIndex = 0;

            CargarPacientes();
        }

        protected void ddlFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvPacientes.PageIndex = 0;
            CargarPacientes();
        }

        protected void gvPacientes_PageIndexChanging(
            object sender, GridViewPageEventArgs e)
        {
            gvPacientes.PageIndex = e.NewPageIndex;
            CargarPacientes();
        }

        protected void gvPacientes_RowCommand(
     object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ModificarPaciente")
            {
                string idPaciente = e.CommandArgument.ToString();

                Session["IdPacienteModificar"] = idPaciente;

                Response.Redirect("~/Administrador/ModificarPaciente.aspx");
            }
            else if (e.CommandName == "EliminarPaciente")
            {
                int idPaciente = Convert.ToInt32(e.CommandArgument);

                try
                {
                    negocio.bajaPaciente(idPaciente);
                }
                catch (Exception)
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "No se pudo eliminar el paciente.";
                    return;
                }

                // Si se eliminó el único registro de la última página, volver una página atrás
                if (gvPacientes.Rows.Count == 1 && gvPacientes.PageIndex > 0)
                {
                    gvPacientes.PageIndex--;
                }

                CargarPacientes();

                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Paciente eliminado correctamente.";
            }
        }
    }
}
