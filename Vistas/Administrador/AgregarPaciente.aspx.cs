using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Datos;
using Entidades;
using Negocio;
namespace Vistas.Administrador
{
    public partial class AgregarPaciente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text =
                        "Usuario: " +
                        Session["Usuario"].ToString();
                }

                CargarProvincias();
            }

        }

        private void CargarProvincias()
        {
            DaoProvincia daoProvincia = new DaoProvincia();

            ddlProvincia.DataSource = daoProvincia.getTablaProvincias();
            ddlProvincia.DataTextField = "Nombre_Provincia";
            ddlProvincia.DataValueField = "ID_Provincia";
            ddlProvincia.DataBind();

            ddlProvincia.Items.Insert(
                0,
                new ListItem("-- Seleccione una Provincia --", "0")
            );
        }

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlLocalidad.Items.Clear();

            ddlLocalidad.Items.Add (new ListItem("-- Seleccione una Provincia --", "0"));

            if (ddlProvincia.SelectedValue == "0")
                return;

            DaoLocalidad daoLocalidad = new DaoLocalidad();

            DataTable tabla = daoLocalidad.getLocalidadesPorProvincia(Convert.ToInt32(ddlProvincia.SelectedValue));

            ddlLocalidad.DataSource = tabla;
            ddlLocalidad.DataTextField = "Nombre_Localidad";
            ddlLocalidad.DataValueField = "ID_Localidad";
            ddlLocalidad.DataBind();

            ddlLocalidad.Items.Insert(
                0,
                new ListItem("-- Seleccione una Provincia --", "0")
            );
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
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

            Paciente pac = new Paciente();

            pac.DNI_Paciente = Convert.ToInt32(txtDni.Text);
            pac.Nombre_Paciente = txtNombre.Text;
            pac.Apellido_Paciente = txtApellido.Text;
            pac.Sexo_Paciente = ddlSexo.SelectedItem.Text;
            pac.Nacionalidad_Paciente = txtNacionalidad.Text;
            pac.FechaNacimiento_Paciente = fechaNacimiento;
            pac.Direccion_Paciente = txtDireccion.Text;
            pac.ID_Localidad = Convert.ToInt32(ddlLocalidad.SelectedValue);
            pac.CorreoElectronico_Paciente = txtEmail.Text;
            pac.Telefono_Paciente = txtTelefono.Text;
            pac.Activo_Paciente = true;
            NegocioPaciente negocio = new NegocioPaciente();
            int filasAfectadas;

            try
            {
                filasAfectadas = negocio.agregarPaciente(pac);
            }
            catch (Exception)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo conectar con la base de datos.";
                return;
            }

            if (filasAfectadas == -1)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Ya existe un paciente con ese DNI.";
                return;
            }

            if (filasAfectadas > 0)

            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Paciente agregado correctamente.";

                LimpiarCampos();
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo agregar el paciente.";
            }

        }

        protected void LimpiarCampos()
        {
            txtDni.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";

            ddlSexo.SelectedIndex = 0;

            txtNacionalidad.Text = "";
            txtFechaNacimiento.Text = "";
            txtDireccion.Text = "";

            ddlProvincia.SelectedIndex = 0;

            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Add(
                new ListItem("-- Seleccione una Provincia --", "0")
            );

            txtTelefono.Text = "";
            txtEmail.Text = "";
        }
    }
}