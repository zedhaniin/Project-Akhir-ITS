using System.Data.SqlClient;

namespace AplikasiKasirKantinSekolah
{
    public class DatabaseConnection
    {
        private readonly string connectionString = @"Data Source=Radiant\SQLEXPRESS;Initial Catalog=db_kantin;Integrated Security=True;";

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }

        public SqlConnection GetConn()
        {
            return new SqlConnection(connectionString);
        }
    }
}