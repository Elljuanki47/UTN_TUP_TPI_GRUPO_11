using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using Entidades;

namespace Datos
{
    internal class AccesoDatos
    {
        private readonly string rutaBDClinica =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=BDClinica;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private SqlConnection ObtenerConexion()
        {
            SqlConnection cn = new SqlConnection(rutaBDClinica);
            cn.Open(); 
            return cn;
        }

        public DataTable ObtenerTabla(string nombreTabla, string consulta, params SqlParameter[] parametros)
        {
            DataTable tabla = new DataTable(nombreTabla);

            using (SqlConnection cn = ObtenerConexion())
            using (SqlDataAdapter adaptador = new SqlDataAdapter(consulta, cn))
            {
                if (parametros != null)
                    adaptador.SelectCommand.Parameters.AddRange(parametros);

                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public int EjecutarConsulta(string consulta, params SqlParameter[] parametros)
        {
            using (SqlConnection cn = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, cn))
            {
                if (parametros != null)
                    comando.Parameters.AddRange(parametros);

                return comando.ExecuteNonQuery();
            }
        }

        public object EjecutarEscalar(string consulta, params SqlParameter[] parametros)
        {
            using (SqlConnection cn = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(consulta, cn))
            {
                if (parametros != null)
                    comando.Parameters.AddRange(parametros);

                return comando.ExecuteScalar();
            }
        }

          
    }
}