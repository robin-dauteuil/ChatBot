using Microsoft.Data.Sqlite;
using MySqlConnector;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Serveur.Data
{
    /// <summary>
    /// Classe abstraite BDDConnector qui permet de créer des connexions à des bases de données MySQL et SQLite.
    /// Cette classe centralise les paramètres de connexion et fournit des méthodes pour créer des objets connexion.
    /// </summary>
    public class BDDConnectorSQLite 
    {

        /*
        // Champs pour la connexion MySQL
        private string server = "localhost"; // Nom du serveur MySQL.
        string database = "chatbotrcs";      // Nom de la base de données MySQL.
        string user = "ster2lune";           // Nom d'utilisateur de la base de données MySQL.
        string password = "test2";           // Mot de passe pour la connexion MySQL.
        string port = "3306";                // Port par défaut pour MySQL.
        string sslM = "none";     */           // Mode SSL, "none" signifie que SSL n'est pas utilisé.

        // Chemin vers la base de données SQLite
        string sqlitePath = "./Data/database.sqlite"; // Chemin relatif vers le fichier SQLite.


        /*
        // Méthode publique pour créer une connexion MySQL
        /// <summary>
        /// Crée et retourne une connexion MySQL.
        /// </summary>
        /// <returns>Un objet <see cref="MySqlConnection"/> permettant de se connecter à la base de données MySQL.</returns>
        public MySqlConnection CreateConn()
        {
            // Chaîne de connexion MySQL construite à partir des attributs définis.
            string connString = string.Format("server={0};port={1};user id={2}; password={3}; database={4}; SslMode={5}", server, port, user, password, database, sslM);

            // Crée et retourne un objet MySqlConnection
            return new MySqlConnection(connString);
        }*/

        // Méthode publique pour créer une connexion SQLite
        /// <summary>
        /// Crée et retourne une connexion SQLite.
        /// </summary>
        /// <returns>Un objet <see cref="SqliteConnection"/> permettant de se connecter à la base de données SQLite.</returns>
        public SqliteConnection CreateSQLiteConn()
        {
            // Chaîne de connexion SQLite utilisant le chemin vers le fichier SQLite
            string connectionString = $"Data Source={sqlitePath}";

            // Crée et retourne un objet SqliteConnection
            return new SqliteConnection(connectionString);
        }

        // Méthode pour exécuter une requête SQLite asynchrone qui retourne des données
        /// <summary>
        /// Exécute une requête SQLite et retourne les résultats sous forme de <see cref="SqliteDataReader"/>.
        /// </summary>
        /// <param name="query">La requête SQL à exécuter.</param>
        /// <param name="parameters">Les paramètres optionnels pour la requête SQL.</param>
        /// <returns>Un objet <see cref="SqliteDataReader"/> contenant les résultats de la requête.</returns>
        public async Task<SqliteDataReader> ExecuteQueryAsync(string query, params (string Name, object Value)[] parameters)
        {
            using (var connection = CreateSQLiteConn())
            {
                await connection.OpenAsync();

                using (var command = new SqliteCommand(query, connection))
                {
                    // Ajouter les paramètres à la commande
                    foreach (var parameter in parameters)
                    {
                        command.Parameters.AddWithValue(parameter.Name, parameter.Value);
                    }

                    // Exécuter la commande de manière asynchrone
                    return await command.ExecuteReaderAsync();
                }
            }
        }

        // Méthode pour exécuter une commande SQLite asynchrone qui ne retourne pas de données (INSERT, UPDATE, DELETE)
        /// <summary>
        /// Exécute une commande SQLite qui ne retourne pas de résultats (par exemple, INSERT, UPDATE, DELETE).
        /// </summary>
        /// <param name="query">La requête SQL à exécuter.</param>
        /// <param name="parameters">Les paramètres optionnels pour la requête SQL.</param>
        /// <returns>Le nombre de lignes affectées.</returns>
        public async Task<int> ExecuteNonQueryAsync(string query, params (string name, object value)[] parameters)
        {
            using (var connection = CreateSQLiteConn())
            {
                await connection.OpenAsync();

                using (var command = new SqliteCommand(query, connection))
                {
                    // Ajouter les paramètres à la commande
                    foreach (var parameter in parameters)
                    {
                        command.Parameters.AddWithValue(parameter.name, parameter.value);
                    }

                    // Exécuter la commande de manière asynchrone
                    return await command.ExecuteNonQueryAsync();
                }
            }
        }


        // Nouvelle méthode pour exécuter une requête qui retourne un SqliteDataReader
        public async Task<SqliteDataReader> ExecuteReaderAsync(string query, params (string name, object value)[] parameters)
        {
            SqliteConnection connection = CreateSQLiteConn();
            await connection.OpenAsync();

            SqliteCommand command = new SqliteCommand(query, connection);
            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter.name, parameter.value);
            }

            // Nous ne fermons pas ici la connexion pour permettre la lecture à partir du reader
            // L'appelant devra fermer la connexion une fois terminé avec le reader
            return await command.ExecuteReaderAsync(CommandBehavior.CloseConnection);
        }
    }
}
