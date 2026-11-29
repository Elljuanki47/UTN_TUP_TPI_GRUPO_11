using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Datos;

namespace Negocio
{
    public class NegocioProvincia
    {
        DaoProvincia dao = new DaoProvincia();

        public DataTable getTablaProvincias()
        {
            return dao.getTablaProvincias();
        }
    }
}
