using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Medico
{
    public partial class MisTurnos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string medico = Session["IdMedicoDemo"] as string;

            if (medico != "medico1" && medico != "medico2")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblUsuario.Text = "Usuario: " + Session["Usuario"];

                ddlTurno.Items.Clear();
                ddlTurno.Items.Add(new System.Web.UI.WebControls.ListItem(
                    "-- Seleccione un turno --", ""));

                if (medico == "medico1")
                {
                    ddlTurno.Items.Add(new System.Web.UI.WebControls.ListItem(
                        "17/11/2026 - 09:00 - Juan Pérez", "1"));
                }
                else
                {
                    ddlTurno.Items.Add(new System.Web.UI.WebControls.ListItem(
                        "17/11/2026 - 10:00 - Ana López", "2"));
                }
            }
        }

        protected void ddlTurno_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlAsistencia.Visible = ddlTurno.SelectedValue != "";
            rblAsistencia.ClearSelection();
            pnlObservacion.Visible = false;
            txtObservacion.Text = "";
        }

        protected void rblAsistencia_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlObservacion.Visible = rblAsistencia.SelectedValue == "P";

            if (!pnlObservacion.Visible)
            {
                txtObservacion.Text = "";
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (ddlTurno.SelectedValue == "")
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Debe seleccionar un turno.";
                return;
            }

            if (rblAsistencia.SelectedValue == "")
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Debe indicar si el paciente estuvo presente o ausente.";
                return;
            }

            if (rblAsistencia.SelectedValue == "P" &&
                txtObservacion.Text.Trim() == "")
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Debe ingresar una observación para el paciente presente.";
                return;
            }

            lblMensaje.ForeColor = System.Drawing.Color.Blue;
            lblMensaje.Text = "Formulario validado correctamente. El registro se implementará al conectar la base de datos.";

            ddlTurno.SelectedIndex = 0;
            rblAsistencia.ClearSelection();
            txtObservacion.Text = "";
            pnlAsistencia.Visible = false;
            pnlObservacion.Visible = false;
        }
    }
}