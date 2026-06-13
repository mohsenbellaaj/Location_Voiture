using Microsoft.Data.SqlClient;

namespace locationvoituree.ADO
{
    public class Connexion
    {
        // MODIFIER CETTE LIGNE SELON VOTRE CONFIGURATION
        private static string connectionString = @"Data Source=LAPTOP-FQT2HG8C;Initial Catalog=LocationVoituresDB;Integrated Security=True;TrustServerCertificate=True;
";

        // Pour SQL Server Express, utilisez :
        // private static string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=LocationVoituresDB;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            return conn;
        }

        public static void SetConnectionString(string server, string database, string user = null, string password = null)
        {
            if (string.IsNullOrEmpty(user))
            {
                connectionString = $"Data Source={server};Initial Catalog={database};Integrated Security=True";
            }
            else
            {
                connectionString = $"Data Source={server};Initial Catalog={database};User Id={user};Password={password}";
            }
        }
    }
}