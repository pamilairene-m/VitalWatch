
using Microsoft.Data.SqlClient;

namespace VitalWatch.util
{
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
                PropertyUtil.GetPropertyString();

            SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            return connection;
        }
    }
}
