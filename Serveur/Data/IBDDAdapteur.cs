using System.Data.Common;

namespace Serveur.Data
{
    public interface IBDDAdapteur
    {
        Task<DbDataReader> ExecuteQueryAsync(string query, params (string name, object value)[] parameters);
        Task<int> ExecuteNonQueryAsync(string query, params (string name, object value)[] parameters);
    }
}
