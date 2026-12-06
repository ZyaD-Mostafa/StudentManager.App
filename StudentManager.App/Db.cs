using System.Data.SqlClient;

namespace StudentManager.App
{
    public static class Db
    {
        public static string ConnectionString { get; } =
            @"Server=(localdb)\MSSQLLocalDB; Database=StudentDb; Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
