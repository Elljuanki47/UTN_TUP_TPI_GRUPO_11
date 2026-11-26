using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador
{
    public partial class AsignarTurno : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
                }

                ddlEspecialidad.Items.Add(new ListItem("-- Seleccione --", "0"));
                ddlEspecialidad.Items.Add(new ListItem("Clínica médica", "1"));
                ddlEspecialidad.Items.Add(new ListItem("Cardiología", "2"));
                ddlEspecialidad.Items.Add(new ListItem("Pediatría", "3"));
                ddlEspecialidad.Items.Add(new ListItem("Dermatología", "4"));

                ddlPaciente.Items.Add(new ListItem("-- Seleccione --", "0"));
                ddlPaciente.Items.Add(new ListItem("11111111 - Juan Pérez", "1"));
                ddlPaciente.Items.Add(new ListItem("22222222 - María González", "2"));

                ddlMedico.Items.Add(new ListItem("-- Seleccione una especialidad --", "0"));
                ddlHora.Items.Add(new ListItem("-- Seleccione médico y fecha --", "0"));
            }
        }

        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            ddlMedico.Items.Clear();
            ddlMedico.Items.Add(new ListItem("-- Seleccione --", "0"));

            if (ddlEspecialidad.SelectedValue == "2")
            {
                ddlMedico.Items.Add(new ListItem("Dra. Laura López", "1"));
            }
            else if (ddlEspecialidad.SelectedValue == "3")
            {
                ddlMedico.Items.Add(new ListItem("Dr. Martín García", "2"));
            }

            ddlHora.Items.Clear();
            ddlHora.Items.Add(new ListItem("-- Seleccione médico y fecha --", "0"));
        }

        protected void ddlMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            CargarHorarios();
        }

        protected void txtDia_TextChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            CargarHorarios();
        }

        protected void CargarHorarios()
        {
            ddlHora.Items.Clear();
            ddlHora.Items.Add(new ListItem("-- Seleccione --", "0"));

            DateTime fecha;

            if (!DateTime.TryParse(txtDia.Text, out fecha))
            {
                return;
            }

            if (fecha.Date < DateTime.Today)
            {
                return;
            }

            if (ddlMedico.SelectedValue == "1")
            {
                if (fecha.DayOfWeek == DayOfWeek.Monday || fecha.DayOfWeek == DayOfWeek.Wednesday || fecha.DayOfWeek == DayOfWeek.Friday)
                {
                    ddlHora.Items.Add(new ListItem("09:00", "09:00"));
                    ddlHora.Items.Add(new ListItem("10:00", "10:00"));
                    ddlHora.Items.Add(new ListItem("11:00", "11:00"));
                    ddlHora.Items.Add(new ListItem("12:00", "12:00"));
                }
            }
            else if (ddlMedico.SelectedValue == "2")
            {
                if (fecha.DayOfWeek == DayOfWeek.Tuesday || fecha.DayOfWeek == DayOfWeek.Thursday)
                {
                    ddlHora.Items.Add(new ListItem("10:00", "10:00"));
                    ddlHora.Items.Add(new ListItem("11:00", "11:00"));
                    ddlHora.Items.Add(new ListItem("12:00", "12:00"));
                    ddlHora.Items.Add(new ListItem("13:00", "13:00"));
                }
            }
        }

        protected void btnAsignar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (!Page.IsValid)
            {
                return;
            }

            DateTime fecha;

            if (!DateTime.TryParse(txtDia.Text, out fecha) ||
                fecha.Date < DateTime.Today)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Seleccione una fecha válida que no sea anterior a hoy.";
                return;
            }

            // Turno ocupado de demostración:
            // Laura López, lunes 23/11/2026 a las 09:00.
            if (ddlMedico.SelectedValue == "1" &&
                fecha.Date == new DateTime(2026, 11, 23) &&
                ddlHora.SelectedValue == "09:00")
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El médico ya tiene un turno asignado en ese día y horario.";
                return;
            }

            lblMensaje.ForeColor = System.Drawing.Color.Blue;
            lblMensaje.Text =
                "Formulario validado. La asignación del turno se implementará en la próxima entrega.";

            LimpiarCampos();
        }

        protected void LimpiarCampos()
        {
            ddlEspecialidad.SelectedIndex = 0;

            ddlMedico.Items.Clear();
            ddlMedico.Items.Add(new ListItem("-- Seleccione una especialidad --", "0"));

            txtDia.Text = "";

            ddlHora.Items.Clear();
            ddlHora.Items.Add(new ListItem("-- Seleccione médico y fecha --", "0"));

            ddlPaciente.SelectedIndex = 0;
        }
    }
}