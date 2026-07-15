using System;
using System.Configuration;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBecas
{
    public class conexion
    {
        private string cadenaConexion;

        public conexion()
        {
            cadenaConexion = ConfigurationManager.ConnectionStrings["BECAS"].ConnectionString;
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
