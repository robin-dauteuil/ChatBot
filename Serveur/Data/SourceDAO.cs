using MySqlConnector;
using Serveur.Model;
using System.Data.Common;

namespace Serveur.Data
{
    public class SourceDAO : BDDConnector, ISourceDAO
    {

        public async Task<List<string>> RécupererToutesSources()
        {
            MySqlConnection conn = CreateConn();
            List<string> sources = new List<string>();

            // Requête SQL pour sélectionner toutes les sources
            string query = "SELECT Nom FROM Sources";

            try
            {
                await conn.OpenAsync();  // Ouvrir la connexion de manière asynchrone

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        // Lire les résultats
                        while (await reader.ReadAsync())
                        {
                            // Ajouter chaque source à la liste
                            sources.Add(reader.GetString("Nom"));
                        }
                    }
                }
            }
            finally
            {
                await conn.CloseAsync();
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
            MySqlConnection conn = CreateConn();
            // Insérer la source si elle n'existe pas encore avec `INSERT IGNORE`
            string insertSourceQuery = @"INSERT IGNORE INTO Sources (Nom) VALUES (@Nom);";

            await conn.OpenAsync(); 
            using (var commandInsert = new MySqlCommand(insertSourceQuery, conn))
            {
                commandInsert.Parameters.AddWithValue("@Nom", nomSource);
                await commandInsert.ExecuteNonQueryAsync(); // Exécuter l'insertion (ou l'ignorer si doublon)
            }

            // Récupérer l'ID de la source, que l'insertion ait eu lieu ou non
            string selectSourceQuery = @"SELECT idSource FROM Sources WHERE Nom = @Nom LIMIT 1";

            using (var commandSelect = new MySqlCommand(selectSourceQuery, conn))
            {
                commandSelect.Parameters.AddWithValue("@Nom", nomSource);
                return Convert.ToInt32(await commandSelect.ExecuteScalarAsync()); // Retourner l'ID de la source
            }
        }


        /// <summary>
        /// Récupère la liste des sources associées à un prospect.
        /// </summary>
        /// <param name="id">L'ID du prospect.</param>
        /// <returns>Une liste de chaînes de caractères contenant les noms des sources.</returns>
        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> sources = new List<string>();

            using (MySqlConnection conn = CreateConn())
            {
                try
                {
                    await conn.OpenAsync();

                    string requete = @"
                        SELECT s.Nom 
                        FROM sources s
                        JOIN provenir p ON s.idSource = p.idSource
                        JOIN prospects pr ON p.idProspect = pr.idProspect
                        WHERE pr.idProspect = @idProspect;
                    ";

                    using (MySqlCommand cmd = new MySqlCommand(requete, conn))
                    {
                        cmd.Parameters.AddWithValue("@idProspect", id);

                        using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                sources.Add(reader.GetString("Nom"));
                            }
                        }
                    }
                }
                finally
                {
                    await conn.CloseAsync();
                }
            }

            return sources;
        }

        
    }
}
