
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Medico
{
    public partial class InicioMedico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdMedicoDemo"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " +
                        Session["Usuario"].ToString();
                }

                if (Session["IdMedicoDemo"].ToString() == "medico1")
                {
                    lblBienvenida.Text = "Bienvenida, Dra. Laura López";
                }
                else if (Session["IdMedicoDemo"].ToString() == "medico2")
                {
                    lblBienvenida.Text = "Bienvenido, Dr. Martín García";
                }

                CargarTurnos();
            }
        }

        protected DataTable ObtenerTurnos()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Fecha");
            dt.Columns.Add("Hora");
            dt.Columns.Add("DNI");
            dt.Columns.Add("Paciente");
            dt.Columns.Add("Asistencia");

            string medico = Session["IdMedicoDemo"].ToString();

            if (medico == "medico1")
            {
                dt.Rows.Add("17/11/2026", "09:00", "11111111", "Juan Pérez", "Pendiente");

                dt.Rows.Add("18/11/2026", "10:00", "22222222", "María González", "Pendiente");

                dt.Rows.Add("20/11/2026", "11:00", "33333333", "Martín García", "Presente");

                dt.Rows.Add("23/11/2026", "09:00", "44444444", "Sofía Gómez", "Ausente");
            }
            else if (medico == "medico2")
            {
                dt.Rows.Add("17/11/2026", "10:00", "22222222", "María González", "Pendiente");

                dt.Rows.Add("19/11/2026", "11:00", "11111111", "Juan Pérez", "Presente");

                dt.Rows.Add("24/11/2026", "12:00", "44444444", "Sofía Gómez", "Pendiente");

                dt.Rows.Add("26/11/2026", "13:00", "33333333", "Martín García", "Ausente");
            }

            return dt;
        }

        protected void CargarTurnos()
        {
            DataTable dt = ObtenerTurnos();

            string busqueda = txtFiltrar.Text.Trim();
            string filtro = "";

            if (busqueda != "")
            {
                string texto = busqueda.Replace("'", "''");

                filtro = "DNI LIKE '%" + texto + "%' OR " + "Paciente LIKE '%" + texto + "%'";
            }

            if (ddlEstado.SelectedValue != "0")
            {
                if (filtro != "")
                {
                    filtro = "(" + filtro + ") AND ";
                }

                filtro += "Asistencia = '" + ddlEstado.SelectedValue + "'";
            }

            DataView vista = new DataView(dt);
            vista.RowFilter = filtro;

            gvTurnos.DataSource = vista;
            gvTurnos.DataBind();

            if (vista.Count == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se encontraron turnos.";
            }
            else
            {
                lblMensaje.Text = "";
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            gvTurnos.PageIndex = 0;
            CargarTurnos();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFiltrar.Text = "";
            ddlEstado.SelectedIndex = 0;
            gvTurnos.PageIndex = 0;

            CargarTurnos();
        }

        protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvTurnos.PageIndex = 0;
            CargarTurnos();
        }

        protected void gvTurnos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTurnos.PageIndex = e.NewPageIndex;
            CargarTurnos();
        }
    }
}
