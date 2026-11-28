using System.Data.SqlClient;

namespace HelpDesk.Data
{
    public static class Database
    {
        public const string ConnectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=HelpDesk_Volobuev;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
