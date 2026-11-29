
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
        NegocioMedico negocio = new NegocioMedico();
        NegocioProvincia negocioProvincia = new NegocioProvincia();
        NegocioLocalidad negocioLocalidad = new NegocioLocalidad();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
                }

                ddlEspecialidad.DataSource = negocio.getTablaEspecialidades();
                ddlEspecialidad.DataTextField = "Nombre_Especialidad";
                ddlEspecialidad.DataValueField = "ID_Especialidad";
                ddlEspecialidad.DataBind();

                ddlEspecialidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                CargarProvincias();
                CargarLocalidades();
            }
        }

        private void CargarProvincias()
        {
            ddlProvincia.DataSource = negocioProvincia.getTablaProvincias();
            ddlProvincia.DataTextField = "Nombre_Provincia";
            ddlProvincia.DataValueField = "ID_Provincia";
            ddlProvincia.DataBind();

            ddlProvincia.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
        }

        private void CargarLocalidades()
        {
            ddlLocalidad.Items.Clear();

            if (ddlProvincia.SelectedValue != "0")
            {
                int idProvincia = Convert.ToInt32(ddlProvincia.SelectedValue);

                ddlLocalidad.DataSource =
                    negocioLocalidad.getLocalidadesPorProvincia(idProvincia);

                ddlLocalidad.DataTextField = "Nombre_Localidad";
                ddlLocalidad.DataValueField = "ID_Localidad";
                ddlLocalidad.DataBind();
            }

            ddlLocalidad.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
        }

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarLocalidades();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            lblMensaje.ForeColor = System.Drawing.Color.Red;

            if (!Page.IsValid)
            {
                return;
            }

            int legajo;

            if (!int.TryParse(txtLegajo.Text, out legajo) || legajo <= 0)
            {
                lblMensaje.Text = "Ingrese un legajo válido.";
                return;
            }

            int dni;

            if (!int.TryParse(txtDni.Text, out dni) || dni <= 0)
            {
                lblMensaje.Text = "Ingrese un DNI válido.";
                return;
            }

            DateTime fechaNacimiento;

            if (!DateTime.TryParse(txtFechaNacimiento.Text, out fechaNacimiento) ||
                fechaNacimiento.Date > DateTime.Today)
            {
                lblMensaje.Text = "Ingrese una fecha de nacimiento válida.";
                return;
            }

            if (ddlProvincia.SelectedValue == "0" ||
                ddlLocalidad.SelectedValue == "0" ||
                ddlEspecialidad.SelectedValue == "0")
            {
                lblMensaje.Text = "Seleccione una provincia, localidad y especialidad.";
                return;
            }

            TimeSpan horaDesde;
            TimeSpan horaHasta;

            if (!TimeSpan.TryParse(txtHoraDesde.Text, out horaDesde) ||
                !TimeSpan.TryParse(txtHoraHasta.Text, out horaHasta))
            {
                lblMensaje.Text = "Ingrese horarios válidos.";
                return;
            }

            if (horaDesde < TimeSpan.Zero ||
                horaHasta >= TimeSpan.FromHours(24) ||
                horaDesde >= horaHasta)
            {
                lblMensaje.Text = "El horario de inicio debe ser anterior al de finalización y ambos deben ser válidos.";
                return;
            }

            List<string> dias = new List<string>();

            foreach (ListItem dia in cblDias.Items)
            {
                if (dia.Selected)
                {
                    dias.Add(dia.Text);
                }
            }

            if (dias.Count == 0)
            {
                lblMensaje.Text = "Seleccione al menos un día de atención.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                txtUsuario.Text.Trim().Length > 50)
            {
                lblMensaje.Text = "Ingrese un nombre de usuario válido.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContrasenia.Text) ||
                txtContrasenia.Text.Length > 100)
            {
                lblMensaje.Text = "Ingrese una contraseña válida.";
                return;
            }

            if (txtContrasenia.Text != txtConfirmarContrasenia.Text)
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }

            Entidades.Medico med = new Entidades.Medico();

            med.Legajo_Medico = legajo;
            med.DNI_Medico = dni;
            med.Nombre_Medico = txtNombre.Text.Trim();
            med.Apellido_Medico = txtApellido.Text.Trim();
            med.Sexo_Medico = ddlSexo.SelectedItem.Text;
            med.Nacionalidad_Medico = txtNacionalidad.Text.Trim();
            med.FechaNacimiento_Medico = fechaNacimiento;
            med.Direccion_Medico = txtDireccion.Text.Trim();
            med.ID_Localidad = Convert.ToInt32(ddlLocalidad.SelectedValue);
            med.ID_Especialidad = Convert.ToInt32(ddlEspecialidad.SelectedValue);
            med.CorreoElectronico_Medico = txtCorreo.Text.Trim();
            med.Telefono_Medico = txtTelefono.Text.Trim();
            med.Activo_Medico = true;
            med.HoraDesde_Medico = horaDesde;
            med.HoraHasta_Medico = horaHasta;

            Usuario usu = new Usuario();

            usu.Nombre_Usuario = txtUsuario.Text.Trim();
            usu.Clave_Usuario = txtContrasenia.Text;
            usu.Tipo_Usuario = "Medico";

            int filasAfectadas;

            try
            {
                filasAfectadas = negocio.agregarMedico(med, usu, dias);
            }
            catch (Exception)
            {
                lblMensaje.Text = "Ocurrió un error durante el registro. Verifique los datos antes de volver a intentarlo.";
                return;
            }

            if (filasAfectadas > 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Médico agregado correctamente.";

                LimpiarCampos();
            }
            else if (filasAfectadas == -1)
            {
                lblMensaje.Text = "Ya existe un médico registrado con ese DNI.";
            }
            else if (filasAfectadas == -2)
            {
                lblMensaje.Text = "Ya existe un médico registrado con ese legajo.";
            }
            else if (filasAfectadas == -3)
            {
                lblMensaje.Text = "El nombre de usuario ingresado ya existe.";
            }
            else
            {
                lblMensaje.Text = "No se pudo completar el registro del médico.";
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
            CargarLocalidades();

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
