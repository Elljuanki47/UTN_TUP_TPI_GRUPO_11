
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador
{
    public partial class ListadoMedicos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
                }

                CargarMedicos();
            }
        }

        protected DataTable ObtenerMedicos()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ID_Medico");
            dt.Columns.Add("Legajo");
            dt.Columns.Add("DNI");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Apellido");
            dt.Columns.Add("Fecha de Nacimiento");
            dt.Columns.Add("Especialidad");
            dt.Columns.Add("Telefono");
            dt.Columns.Add("Email");
            dt.Columns.Add("Horario");

            dt.Rows.Add(
                "1",
                "ME001",
                "28567890",
                "Laura",
                "López",
                "12/04/1978",
                "Cardiología",
                "1133332222",
                "lauralopez@gmail.com",
                "Lun, Mié y Vie 09:00 - 13:00");

            dt.Rows.Add(
                "2",
                "ME002",
                "30123456",
                "Martín",
                "García",
                "25/09/1983",
                "Pediatría",
                "1155554444",
                "martingarcia@gmail.com",
                "Mar y Jue 10:00 - 14:00");

            dt.Rows.Add(
                "3",
                "ME003",
                "77777777",
                "Diego",
                "Gómez",
                "18/01/1975",
                "Clínica Médica",
                "1177776666",
                "diegogomez@gmail.com",
                "Mar y Jue 09:00 - 15:00");

            dt.Rows.Add(
                "4",
                "ME004",
                "88888888",
                "Mariana",
                "López",
                "07/06/1988",
                "Dermatología",
                "1199998888",
                "marianalopez@gmail.com",
                "Lun a Vie 10:00 - 16:00");

            return dt;
        }

        protected void CargarMedicos()
        {
            DataTable dt = ObtenerMedicos();

            string dni = txtDniBuscar.Text.Trim();
            string filtro = "";

            if (dni != "")
            {
                filtro = "DNI LIKE '%" +
                    dni.Replace("'", "''") + "%'";
            }

            if (ddlEspecialidad.SelectedValue != "0")
            {
                if (filtro != "")
                {
                    filtro += " AND ";
                }

                filtro += "Especialidad = '" +
                    ddlEspecialidad.SelectedItem.Text.Replace("'", "''") + "'";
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

        protected void gvMedicos_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ModificarMedico")
            {
                string idMedico = e.CommandArgument.ToString();

                Session["IdMedicoModificar"] = idMedico;

                Response.Redirect("~/Administrador/ModificarMedico.aspx");
            }
        }
    }
}
