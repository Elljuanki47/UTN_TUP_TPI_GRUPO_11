using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class NegocioMedico
    {
        DaoMedico dao = new DaoMedico();
        DaoUsuario daoUsuario = new DaoUsuario();

        public DataTable getTabla()
        {
            return dao.getTablaMedicos();
        }

        public DataTable getTablaEspecialidades()
        {
            return dao.getTablaEspecialidades();
        }
        public int agregarMedico(Medico med, Usuario usu, List<string> dias)
        {
            if (dao.existeDniMedico(med.DNI_Medico, 0))
            {
                return -1;
            }

            if (dao.existeLegajoMedico(med.Legajo_Medico, 0))
            {
                return -2;
            }

            if (daoUsuario.existeNombreUsuario(usu.Nombre_Usuario, 0))
            {
                return -3;
            }

            return dao.agregarMedico(med, usu, dias);
        }

        public int bajaMedico(int idMedico)
        {
            Medico med = new Medico();
            med.ID_Medico = idMedico;

            return dao.bajaMedico(med);
        }
    }
}