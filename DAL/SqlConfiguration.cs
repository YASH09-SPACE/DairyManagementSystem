using System.Data.SqlClient;

namespace DairyManagementSystem.DAL
{
    public class SqlConfiguration
    {
        // IMPORTANT: Replace "YOUR_SERVER_NAME" with your actual SQL Server name from SSMS.
        private static readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=Y:\.Net\DairyManagementSystem\DairyDB.mdf;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}