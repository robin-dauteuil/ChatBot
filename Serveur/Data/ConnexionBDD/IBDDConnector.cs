using System.Data.Common;

namespace Serveur.Data.ConnexionBDD
{
    public interface IBDDConnector
    {
        DbConnection Connection { get; }

        // Methode pour creer une Command bDD générique
        Task<DbCommand> CreateCommandAsync(string query, params (string Name, object Value)[] parameters);


    }
}
