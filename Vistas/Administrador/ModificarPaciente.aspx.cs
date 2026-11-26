using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador
{
    public partial class ModificarPaciente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
                }

                ddlPacientes.Items.Add(
                    new ListItem("-- Seleccione --", "0"));

                ddlPacientes.Items.Add(
                    new ListItem("11111111 - Juan Pérez", "1"));

                ddlPacientes.Items.Add(
                    new ListItem("22222222 - María González", "2"));

                pnlDatosPaciente.Visible = false;

                // Verificar si llegamos desde ListadoPacientes
                if (Session["IdPacienteModificar"] != null)
                {
                    string idPaciente = Session["IdPacienteModificar"].ToString();

                    // Buscar el paciente dentro del DropDownList
                    ListItem paciente = ddlPacientes.Items.FindByValue(idPaciente);

                    if (paciente != null)
                    {
                        // Seleccionar automáticamente al paciente
                        ddlPacientes.SelectedValue = idPaciente;

                        // Ejecutar el evento que precarga sus datos
                        ddlPacientes_SelectedIndexChanged(null, null);
                    }

                    // Limpiar la variable de sesión
                    Session.Remove("IdPacienteModificar");
                }
            }
        }

        protected void ddlPacientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (ddlPacientes.SelectedValue == "0")
            {
                pnlDatosPaciente.Visible = false;
                return;
            }

            pnlDatosPaciente.Visible = true;

            if (ddlPacientes.SelectedValue == "1")
            {
                txtDni.Text = "11111111";
                txtNombre.Text = "Juan";
                txtApellido.Text = "Perez";
                ddlSexo.SelectedIndex = 0;
                txtNacionalidad.Text = "Argentina";
                txtFechaNacimiento.Text = "1995-03-15";
                txtDireccion.Text = "Av. Presidente Perón 1540";

                ddlProvincia.SelectedValue = "1";
                CargarLocalidades();
                ddlLocalidad.SelectedValue = "1";

                txtEmail.Text = "juanperez@gmail.com";
                txtTelefono.Text = "1122223333";
            }
            else if (ddlPacientes.SelectedValue == "2")
            {
                txtDni.Text = "22222222";
                txtNombre.Text = "María";
                txtApellido.Text = "González";
                ddlSexo.SelectedIndex = 1;
                txtNacionalidad.Text = "Argentina";
                txtFechaNacimiento.Text = "1998-07-20";
                txtDireccion.Text = "Av. Cazón 1200";

                ddlProvincia.SelectedValue = "1";
                CargarLocalidades();
                ddlLocalidad.SelectedValue = "2";

                txtEmail.Text = "mariagonzalez@gmail.com";
                txtTelefono.Text = "1144445555";
            }
        }

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarLocalidades();
        }

        protected void CargarLocalidades()
        {
            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Add(
                new ListItem("-- Seleccione --", "0"));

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

        protected void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (!Page.IsValid)
            {
                return;
            }

            DateTime fechaNacimiento;

            if (!DateTime.TryParse(txtFechaNacimiento.Text, out fechaNacimiento) || fechaNacimiento.Date > DateTime.Today)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Ingrese una fecha de nacimiento válida.";
                return;
            }

            lblMensaje.ForeColor = System.Drawing.Color.Blue;
            lblMensaje.Text = "Formulario validado. La modificación del paciente " + "se implementará en la próxima entrega.";
        }
    }
}