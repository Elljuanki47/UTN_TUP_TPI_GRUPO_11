using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Medico
    {
        public int Legajo_Medico { get; set; }
        public int ID_Medico { get; set; }
        public string Nombre_Medico { get; set; }
        public string Apellido_Medico { get; set; }
        public int DNI_Medico { get; set; }
        public string Sexo_Medico { get; set; }
        public string Nacionalidad_Medico { get; set; }
        public DateTime FechaNacimiento_Medico { get; set; }
        public int ID_Especialidad { get; set; }
        public string Direccion_Medico { get; set; }
        public int ID_Localidad { get; set; }
        public string Telefono_Medico { get; set; }
        public string CorreoElectronico_Medico { get; set; }
        public bool Activo_Medico { get; set; }
        //hasta ahi tabla medicos
        public string DiasAtencion_Medico { get; set; }
        public TimeSpan HoraDesde_Medico { get; set; }
        public TimeSpan HoraHasta_Medico { get; set; }
        //tabla horario medicos
    }
}
