using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DaoLocalidad
    {
        AccesoDatos ds = new AccesoDatos();

        public DataTable getLocalidadesPorProvincia(int idProvincia)
        {
            string consulta =
                "SELECT ID_Localidad, Nombre_Localidad " +
                "FROM Localidades " +
                "WHERE ID_Provincia = @idProvincia";

            SqlParameter parametro = new SqlParameter("@idProvincia", idProvincia);

            return ds.ObtenerTabla("Localidades", consulta, parametro);
        }
    }
}