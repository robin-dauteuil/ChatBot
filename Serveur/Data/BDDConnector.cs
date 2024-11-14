using Microsoft.Data.Sqlite;
using MySqlConnector;
using Microsoft.Data.Sqlite;


namespace Serveur.Data
{
    /// <summary>
    /// Classe abstraite permettant de créer une connexion à une base de données
    /// </summary>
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

        /// <summary>
        /// Crée une connexion à la base de données MySQL.
        /// </summary>
        /// <returns>
        /// Une instance de <see cref="MySqlConnection"/> configurée pour se connecter à la base de données MySQL.
        /// </returns>
        public MySqlConnection CreateConn()
        {
            string connString = string.Format("server={0};port={1};user id={2}; password={3}; database={4}", server, port, user, password, database, sslM);
            return new MySqlConnection(connString);
        }

        /// <summary>
        /// Crée une connexion à la base de données SQLite.
        /// </summary>
        /// <returns>
        /// Une instance de <see cref="SqliteConnection"/> configurée pour se connecter à la base de données SQLite.
        /// </returns>
        public SqliteConnection CreateSQLiteConn()
        {
            string connectionString = $"Data Source={sqlitePath}";
            return new SqliteConnection(connectionString);
        }
    }
}