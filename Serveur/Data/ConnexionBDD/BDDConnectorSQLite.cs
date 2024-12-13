using Microsoft.Data.Sqlite;
using System.Data;
using System.Data.Common;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace Serveur.Data.ConnexionBDD
{
    /// <summary>
    /// Connecteur à la base de données SQLite.
    /// </summary>
    public class BDDConnectorSQLite : IBDDConnector
    {
        private SqliteConnection _connection;
        private string sqlitePath = "./Data/database.sqlite"; // Chemin vers la base de données SQLite


        /// <summary>
        /// Connection à la base de données.
        /// </summary>
        DbConnection IBDDConnector.Connection { get => _connection; }


        /// <summary>
        /// Constructeur de la classe BDDConnectorSQLite.
        /// </summary>
        public BDDConnectorSQLite()
        {

            _connection = new SqliteConnection($"Data Source={sqlitePath};");
        }


        /// <summary>
        /// Crée une commande pour la base de données avec les paramètres donnés.
        /// </summary>
        /// <param name="query">requete sql</param>
        /// <param name="parameters">tableau de paramtre</param>
        /// <returns></returns>
        public async Task<DbCommand> CreateCommandAsync(string query, params (string Name, object Value)[] parameters)
        {

            var command = _connection.CreateCommand(); // Creates a generic command
            command.CommandText = query;


            foreach (var parameter in parameters)
            {
                var dbParameter = command.CreateParameter();
                dbParameter.ParameterName = parameter.Name;
                dbParameter.Value = parameter.Value ?? DBNull.Value;
                command.Parameters.Add(dbParameter);
            }

            return command;
        }



    }
}
