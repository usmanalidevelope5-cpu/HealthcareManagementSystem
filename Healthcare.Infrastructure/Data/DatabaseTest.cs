using Microsoft.Data.SqlClient;

namespace Healthcare.Infrastructure.Data
{
    public class DatabaseTest
    {
        public static bool TestConnection(string connectionString)
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                connection.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}