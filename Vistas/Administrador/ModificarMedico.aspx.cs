using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador
{
    public partial class ModificarMedico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
                }

                ddlMedicos.Items.Clear();

                ddlMedicos.Items.Add(new ListItem("-- Seleccione --", "0"));
                ddlMedicos.Items.Add(new ListItem("Dra. Laura López", "1"));
                ddlMedicos.Items.Add(new ListItem("Dr. Martín García", "2"));

                pnlDatosMedico.Visible = false;

                if (Session["IdMedicoModificar"] != null)
                {
                    string idMedico = Session["IdMedicoModificar"].ToString();

                    ListItem medico = ddlMedicos.Items.FindByValue(idMedico);

                    if (medico != null)
                    {
                        ddlMedicos.SelectedValue = idMedico;
                        ddlMedicos_SelectedIndexChanged(null, null);
                    }

                    Session.Remove("IdMedicoModificar");
                }
            }
        }

        protected void ddlMedicos_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlDatosMedico.Visible = ddlMedicos.SelectedValue != "0";
            lblSeleccione.Text = "";
            lblMensaje.Text = "";
            lblDiasError.Text = "";

            if (!pnlDatosMedico.Visible)
            {
                return;
            }

            foreach (ListItem dia in cblDiasAtencion.Items)
            {
                dia.Selected = false;
            }

            if (ddlMedicos.SelectedValue == "1")
            {
                txtLegajo.Text = "ME001";
                txtNombre.Text = "Laura";
                txtApellido.Text = "López";
                txtDni.Text = "28567890";
                ddlSexo.SelectedValue = "2";
                txtNacionalidad.Text = "Argentina";
                txtFechaNacimiento.Text = "1985-06-15";
                ddlEspecialidad.SelectedValue = "1";
                txtDireccion.Text = "Av. Libertador 1200";
                ddlProvincia.SelectedValue = "1";
                ddlLocalidad.SelectedValue = "1";
                txtTelefono.Text = "1145678901";
                txtCorreo.Text = "laura.lopez@ejemplo.com";
                txtUsuarioMedico.Text = "medico1";
                txtHorarioDesde.Text = "09:00";
                txtHorarioHasta.Text = "13:00";

                cblDiasAtencion.Items.FindByValue("Lunes").Selected = true;
                cblDiasAtencion.Items.FindByValue("Miercoles").Selected = true;
                cblDiasAtencion.Items.FindByValue("Viernes").Selected = true;
            }
            else if (ddlMedicos.SelectedValue == "2")
            {
                txtLegajo.Text = "ME002";
                txtNombre.Text = "Martín";
                txtApellido.Text = "García";
                txtDni.Text = "30123456";
                ddlSexo.SelectedValue = "1";
                txtNacionalidad.Text = "Argentina";
                txtFechaNacimiento.Text = "1988-03-20";
                ddlEspecialidad.SelectedValue = "2";
                txtDireccion.Text = "Calle Belgrano 450";
                ddlProvincia.SelectedValue = "1";
                ddlLocalidad.SelectedValue = "2";
                txtTelefono.Text = "1145678902";
                txtCorreo.Text = "martin.garcia@ejemplo.com";
                txtUsuarioMedico.Text = "medico2";
                txtHorarioDesde.Text = "10:00";
                txtHorarioHasta.Text = "14:00";

                cblDiasAtencion.Items.FindByValue("Martes").Selected = true;
                cblDiasAtencion.Items.FindByValue("Jueves").Selected = true;
            }

            txtContraseniaMedico.Text = "";
            txtConfirmarContrasenia.Text = "";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            lblDiasError.Text = "";

            if (ddlMedicos.SelectedValue == "0")
            {
                lblSeleccione.Text = "Debe seleccionar un médico.";
                return;
            }

            if (!Page.IsValid)
            {
                return;
            }

            bool hayDiaSeleccionado = false;

            foreach (ListItem dia in cblDiasAtencion.Items)
            {
                if (dia.Selected)
                {
                    hayDiaSeleccionado = true;
                    break;
                }
            }

            if (!hayDiaSeleccionado)
            {
                lblDiasError.Text = "Debe seleccionar al menos un día.";
                return;
            }

            TimeSpan horaDesde;
            TimeSpan horaHasta;

            if (!TimeSpan.TryParse(txtHorarioDesde.Text, out horaDesde) ||
                !TimeSpan.TryParse(txtHorarioHasta.Text, out horaHasta) ||
                horaDesde >= horaHasta)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El horario inicial debe ser menor al final.";
                return;
            }

            if (txtContraseniaMedico.Text != "" &&
                txtConfirmarContrasenia.Text == "")
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Debe confirmar la nueva contraseña.";
                return;
            }

            lblMensaje.ForeColor = System.Drawing.Color.Green;
            lblMensaje.Text =
                "Formulario validado. La modificación del médico se implementará en la próxima entrega.";
        }
    }
}