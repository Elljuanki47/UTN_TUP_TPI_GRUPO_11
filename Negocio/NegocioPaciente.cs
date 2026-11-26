using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioPaciente
    {
        DaoPaciente dao = new DaoPaciente();

        public DataTable getTabla()
        {
            return dao.getTablaPacientes();
        }

        public DataTable obtenerPacientePorId(int id)
        {
            return dao.obtenerPacientePorId(id);
        }

        public int modificarPaciente(Paciente pac)
        {
            return dao.modificarPaciente(pac);
        }
        public int agregarPaciente(Paciente pac)
        {
            if (dao.existeDniPaciente(pac.DNI_Paciente, 0))
            {
                return -1;
            }

            return dao.agregarPaciente(pac);
        }
        public int bajaPaciente(int idPaciente)
        {
            Paciente pac = new Paciente();
            pac.ID_Paciente = idPaciente;

            return dao.bajaPaciente(pac);
        }
    } 
}
