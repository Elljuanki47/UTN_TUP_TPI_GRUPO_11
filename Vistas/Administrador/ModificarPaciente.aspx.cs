using Datos;
using Entidades;
using Negocio;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas.Administrador
{
    public partial class ModificarPaciente : System.Web.UI.Page
    {
        NegocioPaciente negocio = new NegocioPaciente();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Usuario"] != null)
                {
                    lblUsuario.Text = "Usuario: " + Session["Usuario"].ToString();
                }

                CargarPacientes();
                CargarProvincias();

                pnlDatosPaciente.Visible = false;

                if (Session["IdPacienteModificar"] != null)
                {
                    string idPaciente = Session["IdPacienteModificar"].ToString();

                    ListItem paciente = ddlPacientes.Items.FindByValue(idPaciente);

                    if (paciente != null)
                    {
                        ddlPacientes.SelectedValue = idPaciente;

                        ddlPacientes_SelectedIndexChanged(null, null);
                    }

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

            int idPaciente = Convert.ToInt32(ddlPacientes.SelectedValue);

            DataTable tabla = negocio.obtenerPacientePorId(idPaciente);

            if (tabla.Rows.Count == 0)
            {
                lblMensaje.Text = "No se encontró el paciente.";
                return;
            }

            DataRow fila = tabla.Rows[0];

            txtDni.Text = fila["DNI_Paciente"].ToString();
            txtNombre.Text = fila["Nombre_Paciente"].ToString();
            txtApellido.Text = fila["Apellido_Paciente"].ToString();
            ddlSexo.SelectedValue = fila["Sexo_Paciente"].ToString();
            txtNacionalidad.Text = fila["Nacionalidad_Paciente"].ToString();
            txtFechaNacimiento.Text = Convert.ToDateTime(fila["FechaNacimiento_Paciente"]).ToString("yyyy-MM-dd");
            txtDireccion.Text = fila["Direccion_Paciente"].ToString();
            ddlProvincia.SelectedValue = fila["ID_Provincia"].ToString();
            ddlProvincia_SelectedIndexChanged(null, null);
            ddlLocalidad.SelectedValue = fila["ID_Localidad"].ToString();
            txtEmail.Text = fila["CorreoElectronico_Paciente"].ToString();
            txtTelefono.Text = fila["Telefono_Paciente"].ToString();
        }

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlLocalidad.Items.Clear();

            ddlLocalidad.Items.Add(
                new ListItem("-- Seleccione una Localidad --", "0")
            );

            if (ddlProvincia.SelectedValue == "0")
                return;

            DaoLocalidad daoLocalidad = new DaoLocalidad();

            DataTable tabla = daoLocalidad.getLocalidadesPorProvincia(Convert.ToInt32(ddlProvincia.SelectedValue));

            ddlLocalidad.DataSource = tabla;
            ddlLocalidad.DataTextField = "Nombre_Localidad";
            ddlLocalidad.DataValueField ="ID_Localidad";
            ddlLocalidad.DataBind();

            ddlLocalidad.Items.Insert(
                0,
                new ListItem("-- Seleccione una Localidad --", "0")
            );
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

            Paciente pac = new Paciente();

            pac.ID_Paciente =Convert.ToInt32(ddlPacientes.SelectedValue);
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

            int filasAfectadas = negocio.modificarPaciente(pac);

            if (filasAfectadas > 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;

                lblMensaje.Text = "Paciente modificado correctamente.";
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;

                lblMensaje.Text = "No se pudo modificar el paciente.";
            }
        }

        private void CargarPacientes()
        {
            ddlPacientes.DataSource = negocio.getTabla();
            ddlPacientes.DataTextField = "DNI_Paciente";
            ddlPacientes.DataValueField = "ID_Paciente";
            ddlPacientes.DataBind();
            ddlPacientes.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
        }
    }
}