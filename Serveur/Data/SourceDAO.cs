using Microsoft.Data.Sqlite;
using Serveur.Model;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Serveur.Data
{
    /// <summary>
    /// Classe SourceDAO pour la gestion des interactions avec la table `sources` de la base de données.
    /// </summary>
    public class SourceDAO : ISourceDAO
    {


        private IBDDAdapteur adapteur = new AdapteurSQLite();
        /// <summary>
        /// Récupère toutes les sources disponibles dans la base de données.
        /// </summary>
        /// <returns>Une liste de chaînes contenant les noms des sources.</returns>
        public async Task<List<string>> RécupererToutesSources()
        {
            List<string> sources = new List<string>();

            // Requête SQL pour sélectionner toutes les sources
            string query = "SELECT Nom FROM sources";


             // Utiliser la méthode générique pour exécuter la requête
            using (var reader = await adapteur.ExecuteQueryAsync(query))
            {
                while (await reader.ReadAsync())
                {
                    // Ajouter chaque source à la liste
                    sources.Add(reader.GetString(0));
                }
            }

            return sources;
        }

        /// <summary>
        /// Insère la source dans la table `Sources` si elle n'existe pas, et retourne son ID.
        /// Utilise `INSERT IGNORE` pour éviter d'insérer des doublons.
        /// </summary>
        /// <param name="nomSource">Nom de la source à insérer</param>
        /// <returns>ID de la source existante ou nouvellement créée</returns>
        public async Task<int> InsererSourceSiInexistante(string nomSource)
        {
            // Insérer la source si elle n'existe pas encore
            string insertSourceQuery = @"INSERT INTO sources (Nom) VALUES (@Nom) ON CONFLICT (Nom) DO NOTHING;";
            await adapteur.ExecuteNonQueryAsync(insertSourceQuery, ("@Nom", nomSource));
            int idsource = 0;
            // Récupérer l'ID de la source, que l'insertion ait eu lieu ou non
            string selectSourceQuery = @"SELECT idSource FROM sources WHERE Nom = @Nom LIMIT 1";
            using (var reader = await adapteur.ExecuteQueryAsync(selectSourceQuery, ("@Nom", nomSource)))
            {
                if (await reader.ReadAsync())
                {
                    idsource =  reader.GetInt32(0);
                }
                else
                {
                    // Si la source n'a pas été trouvée, renvoyer -1 ou une autre valeur par défaut indiquant une absence de résultat
                    idsource = -1;
                }
            }

            return idsource;
        }

        /// <summary>
        /// Récupère la liste des sources associées à un prospect.
        /// </summary>
        /// <param name="id">L'ID du prospect.</param>
        /// <returns>Une liste de chaînes de caractères contenant les noms des sources.</returns>
        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> sources = new List<string>();

            // Requête SQL pour récupérer les sources associées à un prospect spécifique
            string query = @"
                SELECT s.Nom 
                FROM sources s
                JOIN provenir p ON s.idSource = p.idSource
                WHERE p.idProspect = @idProspect;
            ";

            // Utiliser la méthode générique pour exécuter la requête
            using (var reader = await adapteur.ExecuteQueryAsync(query, ("@idProspect", id)))
            {
                while (await reader.ReadAsync())
                {
                    sources.Add(reader.GetString(0));
                }
            }

            return sources;
        }
    }
}
