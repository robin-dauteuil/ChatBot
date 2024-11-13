using System.Data.Common;

namespace Serveur.Data
{
    public class AdapteurSQLite : IBDDAdapteur
    {

        private BDDConnectorSQLite _connector;

        public AdapteurSQLite()
        {
            _connector = new BDDConnectorSQLite();
        }

        public async Task<int> ExecuteNonQueryAsync(string query, params (string name, object value)[] parameters)
        {
            return await _connector.ExecuteNonQueryAsync(query, parameters);
        }

        public async Task<DbDataReader> ExecuteQueryAsync(string query, params (string name, object value)[] parameters)
        {
            return await _connector.ExecuteReaderAsync(query, parameters);
        }
    }
}
