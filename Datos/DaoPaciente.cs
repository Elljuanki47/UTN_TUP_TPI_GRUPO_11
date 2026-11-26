using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{ 
    public class DaoPaciente
    {
        AccesoDatos ds = new AccesoDatos();

        public DataTable getTablaPacientes()
        {
            String consulta = "SELECT * FROM Pacientes WHERE Activo_paciente = 1";

            return ds.ObtenerTabla("Pacientes", consulta);
        }

        public int bajaPaciente(Paciente pac)
        {
            String consulta = "UPDATE Pacientes SET Activo_Paciente = 0 " + "WHERE ID_Paciente = " + pac.ID_Paciente;

            return ds.EjecutarConsulta(consulta);
        }

        public int agregarPaciente(Paciente pac)
        {
            string consulta = @"INSERT INTO Pacientes
            (
                DNI_Paciente,
                Nombre_Paciente,
                Apellido_Paciente,
                Sexo_Paciente,
                Nacionalidad_Paciente,
                FechaNacimiento_Paciente,
                Direccion_Paciente,
                ID_Localidad,
                CorreoElectronico_Paciente,
                Telefono_Paciente,
                Activo_Paciente
            )
            VALUES
            (
                @dni,
                @nombre,
                @apellido,
                @sexo,
                @nacionalidad,
                @fechaNacimiento,
                @direccion,
                @idLocalidad,
                @correo,
                @telefono,
                @activo
            )";

            SqlParameter pDni = new SqlParameter("@dni", pac.DNI_Paciente);
            SqlParameter pNombre = new SqlParameter("@nombre", pac.Nombre_Paciente);
            SqlParameter pApellido = new SqlParameter("@apellido", pac.Apellido_Paciente);
            SqlParameter pSexo = new SqlParameter("@sexo", pac.Sexo_Paciente);
            SqlParameter pNacionalidad = new SqlParameter("@nacionalidad", pac.Nacionalidad_Paciente);
            SqlParameter pFechaNacimiento = new SqlParameter("@fechaNacimiento", pac.FechaNacimiento_Paciente);
            SqlParameter pDireccion = new SqlParameter("@direccion", pac.Direccion_Paciente);
            SqlParameter pLocalidad = new SqlParameter("@idLocalidad", pac.ID_Localidad);
            SqlParameter pCorreo = new SqlParameter("@correo", pac.CorreoElectronico_Paciente);
            SqlParameter pTelefono = new SqlParameter("@telefono", pac.Telefono_Paciente);
            SqlParameter pActivo = new SqlParameter("@activo", pac.Activo_Paciente);

            return ds.EjecutarConsulta(
                consulta,
                pDni,
                pNombre,
                pApellido,
                pSexo,
                pNacionalidad,
                pFechaNacimiento,
                pDireccion,
                pLocalidad,
                pCorreo,
                pTelefono,
                pActivo
            );
        }
        public DataTable obtenerPacientePorId(int idPaciente)
        {
            string consulta = @"SELECT p.*, l.ID_Provincia FROM Pacientes p 
                INNER JOIN Localidades l
                ON p.ID_Localidad = l.ID_Localidad
                WHERE p.ID_Paciente = @idPaciente";

            SqlParameter parametro = new SqlParameter("@idPaciente", idPaciente);

            return ds.ObtenerTabla("Paciente", consulta, parametro);
        }

        public int modificarPaciente(Paciente pac)
        {
            string consulta = @" UPDATE Pacientes
                SET
                    DNI_Paciente = @dni,
                    Nombre_Paciente = @nombre,
                    Apellido_Paciente = @apellido,
                    Sexo_Paciente = @sexo,
                    Nacionalidad_Paciente = @nacionalidad,
                    FechaNacimiento_Paciente = @fechaNacimiento,
                    Direccion_Paciente = @direccion,
                    ID_Localidad = @idLocalidad,
                    CorreoElectronico_Paciente = @correo,
                    Telefono_Paciente = @telefono
                WHERE ID_Paciente = @idPaciente";

            SqlParameter pId = new SqlParameter("@idPaciente", pac.ID_Paciente);
            SqlParameter pDni = new SqlParameter("@dni", pac.DNI_Paciente);
            SqlParameter pNombre = new SqlParameter("@nombre", pac.Nombre_Paciente);
            SqlParameter pApellido = new SqlParameter("@apellido", pac.Apellido_Paciente);
            SqlParameter pSexo = new SqlParameter("@sexo", pac.Sexo_Paciente);
            SqlParameter pNacionalidad = new SqlParameter("@nacionalidad", pac.Nacionalidad_Paciente);
            SqlParameter pFecha = new SqlParameter("@fechaNacimiento", pac.FechaNacimiento_Paciente);
            SqlParameter pDireccion = new SqlParameter("@direccion", pac.Direccion_Paciente);
            SqlParameter pLocalidad = new SqlParameter("@idLocalidad", pac.ID_Localidad);
            SqlParameter pCorreo = new SqlParameter("@correo", pac.CorreoElectronico_Paciente);
            SqlParameter pTelefono = new SqlParameter("@telefono", pac.Telefono_Paciente);

            return ds.EjecutarConsulta(
                consulta,
                pId,
                pDni,
                pNombre,
                pApellido,
                pSexo,
                pNacionalidad,
                pFecha,
                pDireccion,
                pLocalidad,
                pCorreo,
                pTelefono
            );
        }
        public bool existeDniPaciente(int dni, int idExcluir)
        {
            string consulta = @"SELECT COUNT(*) FROM Pacientes
                WHERE DNI_Paciente = @dni AND ID_Paciente <> @idExcluir";

            SqlParameter pDni = new SqlParameter("@dni", dni);
            SqlParameter pId = new SqlParameter("@idExcluir", idExcluir);

            int cantidad = Convert.ToInt32(ds.EjecutarEscalar(consulta, pDni, pId));

            return cantidad > 0;
        }

    }
}
