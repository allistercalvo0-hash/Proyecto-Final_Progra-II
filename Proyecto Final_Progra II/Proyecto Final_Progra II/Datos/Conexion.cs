
using Microsoft.Data.SqlClient;

namespace GestionProductosVentas.Datos
{
    public class Conexion
    {
        private readonly string cadenaConexion =
            @"Server=.\SQLEXPRESS;Database=GestionProductosVentas;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
