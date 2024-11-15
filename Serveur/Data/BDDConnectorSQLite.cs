using Microsoft.Data.Sqlite;
using System.Data;
using System.Data.Common;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace Serveur.Data
{
    public class BDDConnectorSQLite : IBDDConnector
    {
        private SqliteConnection _connection;
        private string sqlitePath = "./Data/database.sqlite"; // Chemin vers la base de données SQLite
        

        
        DbConnection IBDDConnector.Connection { get => _connection; }


        public BDDConnectorSQLite(IConfiguration configuration)
        {
            // Retrieve the relative database path from configuration
            var relativePath = configuration["DatabaseSettings:DatabasePath"];
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            sqlitePath = Path.GetFullPath(Path.Combine(basePath, relativePath));

            // Initialize the connection
            _connection = new SqliteConnection($"Data Source={sqlitePath};");
        }


        // Generic method to create a DbCommand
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
