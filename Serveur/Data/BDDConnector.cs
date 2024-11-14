using Microsoft.Data.Sqlite;
using System.Data;
using System.Threading.Tasks;

namespace Serveur.Data
{
    public class BDDConnectorSQLite
    {
        private SqliteConnection _connection;
        private string sqlitePath = "./Data/database.sqlite"; // Chemin vers la base de données SQLite
        

        // Constructeur qui initialise la connexion mais ne l'ouvre pas
        public BDDConnectorSQLite()
        {
            _connection = CreateSQLiteConn(); // Crée la connexion mais ne l'ouvre pas encore
        }

        // Méthode pour initialiser la connexion de manière asynchrone
        public async Task InitializeAsync()
        {
            if (_connection.State != ConnectionState.Open)
            {
                await _connection.OpenAsync();
            }
        }

        // Méthode privée pour créer la connexion SQLite
        private SqliteConnection CreateSQLiteConn()
        {
            string connectionString = $"Data Source={sqlitePath};Cache=Shared;";
            return new SqliteConnection(connectionString);
        }

        // Méthode pour exécuter une requête SQLite asynchrone qui retourne des données
        public async Task<SqliteDataReader> ExecuteQueryAsync(string query, params (string Name, object Value)[] parameters)
        {

            SqliteConnection con = new SqliteConnection($"Data Source={sqlitePath};Cache=Shared;");
            await con.OpenAsync();

            /*
            // Vérifie si la connexion est ouverte
            if (_connection.State != ConnectionState.Open)
            {
                await _connection.OpenAsync();
            }*/

            var command = new SqliteCommand(query, con);
            // Ajouter les paramètres à la commande
            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter.Name, parameter.Value);
            }

            // Exécuter la commande de manière asynchrone
            return await command.ExecuteReaderAsync();
            
        }

        // Méthode pour exécuter une commande SQLite asynchrone qui ne retourne pas de données
        public async Task<int> ExecuteNonQueryAsync(string query, params (string Name, object Value)[] parameters)
        {

            SqliteConnection con = new SqliteConnection($"Data Source={sqlitePath};Cache=Shared;");
            await con.OpenAsync();
            // Vérifie si la connexion est ouverte
            /*if (_connection.State != ConnectionState.Open)
            {
                await _connection.OpenAsync();
            }*/

            int result = 0;
            var command = new SqliteCommand(query, con);
           
            // Ajouter les paramètres à la commande
            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter.Name, parameter.Value);
            }

            // Exécuter la commande de manière asynchrone
            result  = await command.ExecuteNonQueryAsync();
            
            return result;
        }

    }
}
