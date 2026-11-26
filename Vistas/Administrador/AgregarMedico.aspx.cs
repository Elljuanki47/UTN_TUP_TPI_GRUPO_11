using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;


namespace Vistas.Administrador
{
    public partial class AgregarMedico : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
                }

                NegocioMedico negocio = new NegocioMedico();

                ddlEspecialidad.DataSource = negocio.getTablaEspecialidades();
                ddlEspecialidad.DataTextField = "Nombre_Especialidad";
                ddlEspecialidad.DataValueField = "ID_Especialidad";
                ddlEspecialidad.DataBind();

                ddlEspecialidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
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

            DateTime fechaNacimiento;

            if (!DateTime.TryParse(txtFechaNacimiento.Text, out fechaNacimiento) ||
                fechaNacimiento.Date > DateTime.Today)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Ingrese una fecha de nacimiento válida.";
                return;
            }

            TimeSpan horaDesde;
            TimeSpan horaHasta;

            TimeSpan.TryParse(txtHoraDesde.Text, out horaDesde);
            TimeSpan.TryParse(txtHoraHasta.Text, out horaHasta);

            if (horaDesde >= horaHasta)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El horario de inicio debe ser anterior al de finalización.";
                return;
            }

            bool seleccionoDia = false;
            List<string> dias = new List<string>();

            foreach (ListItem dia in cblDias.Items)
            {
                if (dia.Selected)
                {
                    seleccionoDia = true;
                    dias.Add(dia.Text);
                }
            }

            if (!seleccionoDia)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Seleccione al menos un día de atención.";
                return;
            }

            Entidades.Medico med = new Entidades.Medico();

            med.Legajo_Medico = Convert.ToInt32(txtLegajo.Text);
            med.DNI_Medico = Convert.ToInt32(txtDni.Text);
            med.Nombre_Medico = txtNombre.Text;
            med.Apellido_Medico = txtApellido.Text;
            med.Sexo_Medico = ddlSexo.SelectedItem.Text;
            med.Nacionalidad_Medico = txtNacionalidad.Text;
            med.FechaNacimiento_Medico = fechaNacimiento;
            med.Direccion_Medico = txtDireccion.Text;
            med.ID_Localidad = Convert.ToInt32(ddlLocalidad.SelectedValue);
            med.ID_Especialidad = Convert.ToInt32(ddlEspecialidad.SelectedValue);
            med.CorreoElectronico_Medico = txtCorreo.Text;
            med.Telefono_Medico = txtTelefono.Text;
            med.Activo_Medico = true;
            med.HoraDesde_Medico = horaDesde;
            med.HoraHasta_Medico = horaHasta;

            Usuario usu = new Usuario();

            usu.Nombre_Usuario = txtUsuario.Text;
            usu.Clave_Usuario = txtContrasenia.Text;
            usu.Tipo_Usuario = "Medico";

            NegocioMedico negocio = new NegocioMedico();

            int filasAfectadas = negocio.agregarMedico(med, usu, dias);

            if (filasAfectadas > 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Medico agregado correctamente.";

                LimpiarCampos();
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo agregar el medico.";
            }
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