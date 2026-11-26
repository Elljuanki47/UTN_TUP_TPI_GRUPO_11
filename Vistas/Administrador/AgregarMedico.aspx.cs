using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador
{
    public partial class AgregarMedico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["Usuario"] != null)
            {
                lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
            }

        }
        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Add(new ListItem("-- Seleccione --", "0"));

            if (ddlProvincia.SelectedValue == "1")
            {
                ddlLocalidad.Items.Add(new ListItem("San Fernando", "1"));
                ddlLocalidad.Items.Add(new ListItem("Tigre", "2"));
                ddlLocalidad.Items.Add(new ListItem("San Isidro", "3"));
            }
            else if (ddlProvincia.SelectedValue == "2")
            {
                ddlLocalidad.Items.Add(new ListItem("Córdoba Capital", "4"));
                ddlLocalidad.Items.Add(new ListItem("Villa Carlos Paz", "5"));
            }
            else if (ddlProvincia.SelectedValue == "3")
            {
                ddlLocalidad.Items.Add(new ListItem("Rosario", "6"));
                ddlLocalidad.Items.Add(new ListItem("Santa Fe Capital", "7"));
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (!Page.IsValid)
            {
                return;
            }

            bool seleccionoDia = false;

            foreach (ListItem dia in cblDias.Items)
            {
                if (dia.Selected)
                {
                    seleccionoDia = true;
                }
            }

            if (!seleccionoDia)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Seleccione al menos un dia de atencion.";
                return;
            }

            TimeSpan horaDesde;
            TimeSpan horaHasta;

            if (!TimeSpan.TryParse(txtHoraDesde.Text, out horaDesde) || !TimeSpan.TryParse(txtHoraHasta.Text, out horaHasta))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Ingrese ambos horarios de antencion.";
                return;
            }

            if (horaDesde >= horaHasta)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El horario de inicio debe ser anterior al de finalizacion";
                return;
            }

            lblMensaje.ForeColor = System.Drawing.Color.Blue;
            lblMensaje.Text = "Formulario validado. El registro del medico se implementara en la proxima entrega.";
            LimpiarCampos();
        }

        protected void LimpiarCampos()
        {
            txtLegajo.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtDni.Text = "";

            ddlSexo.SelectedIndex = 0;
            txtNacionalidad.Text = "";
            txtFechaNacimiento.Text = "";

            txtDireccion.Text = "";

            ddlProvincia.SelectedIndex = 0;

            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Add(new ListItem("-- Seleccione una provincia primero --", "0"));

            txtTelefono.Text = "";

            txtCorreo.Text = "";
            txtUsuario.Text = "";
            txtContrasenia.Text = "";
            txtConfirmarContrasenia.Text = "";

            ddlEspecialidad.SelectedIndex = 0;

            foreach (ListItem dia in cblDias.Items)
            {
                dia.Selected = false;
            }

            txtHoraDesde.Text = "";
            txtHoraHasta.Text = "";
        }
    }
}