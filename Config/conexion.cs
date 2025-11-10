namespace Proyect_Libros.Config
{
    using Microsoft.Data.SqlClient;

    internal class conexion
    {
        private readonly string cadena_conexion =
            "Server=.;Database=pubs;User Id=sa;Password=123;TrustServerCertificate=True;";

        public SqlConnection obtenerConexion()
        {
            return new SqlConnection(cadena_conexion);
        }
    }
}

