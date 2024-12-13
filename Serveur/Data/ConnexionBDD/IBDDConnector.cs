using System.Data.Common;

namespace Serveur.Data.ConnexionBDD
{
    /// <summary>
    /// Interface pour les connecteurs à la base de données.
    /// </summary>
    public interface IBDDConnector
    {
        /// <summary>
        /// Connection à la base de données.
        /// </summary>
        DbConnection Connection { get; }

        // Methode pour creer une Command bDD générique
        Task<DbCommand> CreateCommandAsync(string query, params (string Name, object Value)[] parameters);


    }
}
