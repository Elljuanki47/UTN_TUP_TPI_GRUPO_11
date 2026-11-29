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
    public class DaoMedico
    {
        AccesoDatos ds = new AccesoDatos();

        public int agregarMedico(Medico med, Usuario usu, List<string> dias)
        {


            string consultaMedico = @"INSERT INTO Medicos
            (
                Legajo_Medico,
                DNI_Medico,
                ID_Especialidad,
                Nombre_Medico,
                Apellido_Medico,
                Sexo_Medico,
                Nacionalidad_Medico,
                FechaNacimiento_Medico,
                Direccion_Medico,
                ID_Localidad,
                CorreoElectronico_Medico,
                Telefono_Medico,
                Activo_Medico
            )
            VALUES
            (
                @legajo, @dni, @especialidad, @nombre,
                @apellido, @sexo, @nacionalidad, @fecha,
                @direccion, @localidad, @correo, @telefono, 1
            );

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] ParametrosMedico = new SqlParameter[]
            {
                    new SqlParameter("@legajo", med.Legajo_Medico),
                    new SqlParameter("@dni", med.DNI_Medico),
                    new SqlParameter("@especialidad", med.ID_Especialidad),
                    new SqlParameter("@nombre", med.Nombre_Medico),
                    new SqlParameter("@apellido", med.Apellido_Medico),
                    new SqlParameter("@sexo", med.Sexo_Medico),
                    new SqlParameter("@nacionalidad", med.Nacionalidad_Medico),
                    new SqlParameter("@fecha", med.FechaNacimiento_Medico),
                    new SqlParameter("@direccion", med.Direccion_Medico),
                    new SqlParameter("@localidad", med.ID_Localidad),
                    new SqlParameter("@correo", med.CorreoElectronico_Medico),
                    new SqlParameter("@telefono", med.Telefono_Medico)
            };

            int idMedico = (int)ds.EjecutarEscalar(consultaMedico, ParametrosMedico);
            if (idMedico <= 0)
            {
                return 0; // Error al insertar el médico
            }

            string consultaUsuario = @"INSERT INTO Usuarios
            (
                Nombre_Usuario,
                ClaveHash_Usuario,
                Tipo_Usuario,
                ID_Medico,
                Activo_Usuario
            )
            VALUES
            (
                @usuario,
                CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @clave), 2),
                'Medico',
                @idMedico,
                1
            )";
            SqlParameter pUsuario = new SqlParameter("@usuario", usu.Nombre_Usuario.Trim());
            SqlParameter pClave = new SqlParameter("@clave", SqlDbType.VarChar, 100)
            {
                Value = usu.Clave_Usuario
            };
            SqlParameter pIdMedico = new SqlParameter("@idMedico", idMedico);

            int tablaUsuario = ds.EjecutarConsulta(consultaUsuario, pUsuario, pClave, pIdMedico);

            string consultaHorario = @"INSERT INTO HorariosMedicos
            (
                ID_Medico,
                DiaSemana_Horario,
                HoraDesde_Horario,
                HoraHasta_Horario
            )
            VALUES
            (
                @idMedico, @dia, @desde, @hasta
            )";
            int tablaHorario = 0;
            foreach (string dia in dias)
            {
                SqlParameter pIdMedicousu = new SqlParameter("@idMedico", idMedico);
                SqlParameter pDia = new SqlParameter("@dia", dia);
                SqlParameter pDesde = new SqlParameter("@desde", med.HoraDesde_Medico);
                SqlParameter pHasta = new SqlParameter("@hasta", med.HoraHasta_Medico);
                tablaHorario += ds.EjecutarConsulta(consultaHorario, pIdMedicousu, pDia, pDesde, pHasta);
            }
            if (tablaUsuario > 0 && tablaHorario == dias.Count)
            {
                return idMedico;
            }
            else
            {
                return 0;
            }
        }


        public DataTable getTablaMedicos()
        {
            string consulta = @"
            SELECT
                    m.ID_Medico,
                    m.Legajo_Medico AS Legajo,
                    m.DNI_Medico AS DNI,
                    m.Nombre_Medico AS Nombre,
                    m.Apellido_Medico AS Apellido,
                    m.FechaNacimiento_Medico AS [Fecha de Nacimiento],
                    m.ID_Especialidad, e.Nombre_Especialidad AS Especialidad,
                    m.Telefono_Medico AS Telefono,
                    m.CorreoElectronico_Medico AS Email,

            STUFF((
            SELECT ', ' + h.DiaSemana_Horario
                + ' ' +
                CONVERT(VARCHAR(5), h.HoraDesde_Horario, 108)
                + ' - ' +
                CONVERT(VARCHAR(5), h.HoraHasta_Horario, 108)
            FROM HorariosMedicos h
            WHERE h.ID_Medico = m.ID_Medico
            FOR XML PATH('')
        ), 1, 2, '') AS Horario

            FROM Medicos m
                INNER JOIN Especialidades e
                ON m.ID_Especialidad = e.ID_Especialidad

            WHERE m.Activo_Medico = 1";

            return ds.ObtenerTabla("Medicos", consulta);
        }

        public DataTable getTablaEspecialidades()
        {
            string consulta = "SELECT * FROM Especialidades";
            return ds.ObtenerTabla("Especialidades", consulta);
        }

        public int bajaMedico(Medico med)
        {
            string consulta = @"UPDATE Medicos
                                SET Activo_Medico = 0
                                WHERE ID_Medico = @idMedico
                                AND Activo_Medico = 1";

            SqlParameter parametro = new SqlParameter("@idMedico", med.ID_Medico);

            return ds.EjecutarConsulta(consulta, parametro);
        }

        public bool existeDniMedico(int dni, int idExcluir)
        {
            string consulta = @"SELECT COUNT(*) FROM Medicos WHERE DNI_Medico = @dni AND ID_Medico <> @idExcluir"; 

            SqlParameter pDni = new SqlParameter("@dni", dni);
            SqlParameter pId = new SqlParameter("@idExcluir", idExcluir);

            int cantidad = Convert.ToInt32(ds.EjecutarEscalar(consulta, pDni, pId));

            return cantidad > 0;
        }

        public bool existeLegajoMedico(int legajo, int idExcluir)
        {
            string consulta = @"SELECT COUNT (*) FROM Medicos WHERE Legajo_Medico = @legajo AND ID_Medico <> @idExcluir";

            SqlParameter pLegajo = new SqlParameter("@legajo", legajo);
            SqlParameter pId = new SqlParameter("@idExcluir", idExcluir);

            int cantidad = Convert.ToInt32(ds.EjecutarEscalar(consulta, pLegajo, pId));

            return cantidad > 0;
        }
    }
}