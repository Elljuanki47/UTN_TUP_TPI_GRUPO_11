using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Paciente
    {
        public int ID_Paciente { get; set; }
        public int DNI_Paciente { get; set; }
        public string Nombre_Paciente { get; set; }
        public string Apellido_Paciente { get; set; }
        public string Sexo_Paciente { get; set; }
        public string Nacionalidad_Paciente { get; set; }
        public DateTime FechaNacimiento_Paciente { get; set; }
        public string Direccion_Paciente { get; set; }
        public int ID_Localidad { get; set; }
        public string CorreoElectronico_Paciente { get; set; }
        public string Telefono_Paciente { get; set; }
        public bool Activo_Paciente { get; set; }
    }
}
