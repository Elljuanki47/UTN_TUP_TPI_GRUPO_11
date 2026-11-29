using System;
using System.Data;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DaoUsuario
    {
        AccesoDatos ds = new AccesoDatos();

        public Usuario ValidarUsuario(string nombreUsuario, string clave)
        {
            string consulta =
                "SELECT u.ID_Usuario, u.Nombre_Usuario, u.Tipo_Usuario, u.ID_Medico, " +
                "CASE WHEN m.ID_Medico IS NULL THEN u.Nombre_Usuario " +
                "     ELSE m.Nombre_Medico + ' ' + m.Apellido_Medico END AS NombreMostrar " +
                "FROM Usuarios u " +
                "LEFT JOIN Medicos m ON m.ID_Medico = u.ID_Medico " +
                "WHERE u.Nombre_Usuario = @usuario " +
                "AND u.ClaveHash_Usuario = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @clave), 2) " +
                "AND u.Activo_Usuario = 1 " +
                "AND (m.ID_Medico IS NULL OR m.Activo_Medico = 1)";

            SqlParameter pUsuario = new SqlParameter("@usuario", SqlDbType.VarChar, 50);
            pUsuario.Value = nombreUsuario;

            SqlParameter pClave = new SqlParameter("@clave", SqlDbType.VarChar, 100);
            pClave.Value = clave;

            DataTable tabla = ds.ObtenerTabla("Usuarios", consulta, pUsuario, pClave);

            if (tabla.Rows.Count == 0)
                return null; 

            DataRow fila = tabla.Rows[0];

            Usuario usuario = new Usuario();
            usuario.ID_Usuario = Convert.ToInt32(fila["ID_Usuario"]);
            usuario.Nombre_Usuario = fila["Nombre_Usuario"].ToString();
            usuario.Tipo_Usuario = fila["Tipo_Usuario"].ToString();
            usuario.ID_Medico = fila["ID_Medico"] == DBNull.Value ? (int?)null : Convert.ToInt32(fila["ID_Medico"]);
            usuario.NombreMostrar = fila["NombreMostrar"].ToString();

            return usuario;
        }

        public bool existeNombreUsuario(string nombreUsuario, int idExcluir)
        {
            string consulta = @"SELECT COUNT (*) FROM Usuarios WHERE Nombre_Usuario = @usuario AND ID_Usuario <> @idExcluir";

            SqlParameter pUsuario = new SqlParameter("@usuario", SqlDbType.VarChar, 50);

            pUsuario.Value = nombreUsuario.Trim();

            SqlParameter pId = new SqlParameter("@idExcluir", idExcluir);

            int cantidad = Convert.ToInt32(ds.EjecutarEscalar(consulta, pUsuario, pId));

            return cantidad > 0;
        }
    }
}