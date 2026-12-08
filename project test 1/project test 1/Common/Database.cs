using System.Configuration;
using System.Data.SqlClient;

namespace project.Common
{
    class Database
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings["PerfumeShop"].ConnectionString;
            return new SqlConnection(connectionString);
        }
    }
}
