using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidades;

namespace Negocio
{
    public class NegocioUsuario
    {
        private DaoUsuario dao = new DaoUsuario();

        public Usuario ValidarUsuario(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(clave))
                return null;

            return dao.ValidarUsuario(nombreUsuario.Trim(), clave);
        }
    }
}