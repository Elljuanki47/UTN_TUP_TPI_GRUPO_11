using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Datos;

namespace Negocio
{
    public class NegocioLocalidad
    {
        DaoLocalidad dao = new DaoLocalidad();

        public DataTable getLocalidadesPorProvincia(int idProvincia)
        {
            return dao.getLocalidadesPorProvincia(idProvincia);
        }
    }
}
