using Microsoft.Data.Sqlite;
namespace WebAPI.DAL
{
    public class Database
    {
        public static string ConnectionString = "data Source=data/todo.db;";

        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
