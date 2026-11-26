using System.Data;

namespace Datos
{
    public class DaoProvincia
    {
        AccesoDatos ds = new AccesoDatos();

        public DataTable getTablaProvincias()
        {
            string consulta = "SELECT ID_Provincia, Nombre_Provincia FROM Provincias";

            return ds.ObtenerTabla("Provincias", consulta);
        }
    }
}