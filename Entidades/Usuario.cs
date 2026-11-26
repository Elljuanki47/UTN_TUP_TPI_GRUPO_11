using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Usuario
{
    public int ID_Usuario { get; set; }
    public string Nombre_Usuario { get; set; }
    public string Tipo_Usuario { get; set; }
    public int? ID_Medico { get; set; }
    public string NombreMostrar { get; set; }

        public string Clave_Usuario { get; set; }
    }
}

