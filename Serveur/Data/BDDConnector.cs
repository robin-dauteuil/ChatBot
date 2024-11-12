using Microsoft.Data.Sqlite;
using MySqlConnector;
using Microsoft.Data.Sqlite;


namespace Serveur.Data
{
    public abstract class BDDConnector
    {
        private string server = "localhost";
        string database = "chatbotrcs";
        string user = "ster2lune";
        string password = "test2";
        string port = "3306";
        string sslM = "none";
        string sqlitePath = "./Data/database.sqlite"; // Chemin vers la base de données SQLite
        //string sqlitePath = "/app/database.sqlite";

        public MySqlConnection CreateConn()
        {
            string connString = string.Format("server={0};port={1};user id={2}; password={3}; database={4}", server, port, user, password, database, sslM);
            return new MySqlConnection(connString);
        }

        public SqliteConnection CreateSQLiteConn()
        {
            string connectionString = $"Data Source={sqlitePath}";
            return new SqliteConnection(connectionString);
        }
    }
}