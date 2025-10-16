using Microsoft.Data.SqlClient;

namespace Project_Mata_kuliah_Thaskia
{
    public class DatabaseConnection
    {
        private static string connectionString =
                   @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_MataKuliah;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
