using Microsoft.Data.Sqlite;
using Serveur.Data.ConnexionBDD;
using Serveur.Model.Prospects;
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


        private IBDDConnector _connector;

        public SourceDAO(IBDDConnector connector)
        {
            _connector = connector;
        }

        /// <summary>
        /// Récupère toutes les sources disponibles dans la base de données.
        /// </summary>
        /// <returns>Une liste de chaînes contenant les noms des sources.</returns>
        public async Task<ApiReponse<List<string>>> RécupererToutesSources()
        {
            List<string> sources = new List<string>();
            ApiReponse<List<string>> apiReponse = new ApiReponse<List<string>>();
            try
            {
                if(_connector.Connection.State != ConnectionState.Open)
                    await _connector.Connection.OpenAsync();
                // SQL query to retrieve all source names
                string query = "SELECT Nom FROM sources";

                // Execute the query using a command created by CreateCommandAsync
                using (var command = await _connector.CreateCommandAsync(query))
                {
                    var reader = await command.ExecuteReaderAsync();

                    while (await reader.ReadAsync())
                    {
                        // Add each source name to the list
                        sources.Add(reader.GetString(0));
                    }
                    if (sources.Count == 0)
                    {
                        apiReponse.Message = "Aucune source trouvée";
                        apiReponse.Success = 1;
                    }
                    else
                    {
                        apiReponse.Message = "Sources trouvées";
                        apiReponse.Success = 0;
                        apiReponse.Data = sources;
                    }
                }
            }
            catch (Exception ex) 
            {
                throw ex;
            }
            finally
            {
                if(_connector.Connection.State == ConnectionState.Open)
                    await _connector.Connection.CloseAsync();
            }

            return apiReponse;
        }

        /// <summary>
        /// Insère la source dans la table `Sources` si elle n'existe pas, et retourne son ID.
        /// Utilise `INSERT IGNORE` pour éviter d'insérer des doublons.
        /// </summary>
        /// <param name="nomSource">Nom de la source à insérer</param>
        /// <returns>ID de la source existante ou nouvellement créée</returns>
        public async Task<int> InsererSourceSiInexistante(string nomSource)
        {
            int idSource;
            try
            {
                await _connector.Connection.OpenAsync();
                // Requête SQL pour insérer la source si elle n'existe pas déjà
                string insertSourceQuery = @"INSERT INTO sources (Nom) VALUES (@Nom) ON CONFLICT (Nom) DO NOTHING;";

                // Utiliser CreateCommandAsync pour exécuter la requête d'insertion
                using (var insertCommand = await _connector.CreateCommandAsync(insertSourceQuery, ("@Nom", nomSource)))
                {
                    await insertCommand.ExecuteNonQueryAsync();
                }

                // Requête SQL pour récupérer l'ID de la source
                string selectSourceQuery = @"SELECT idSource FROM sources WHERE Nom = @Nom LIMIT 1";
                

                // Utiliser CreateCommandAsync pour exécuter la requête de sélection
                using (var selectCommand = await _connector.CreateCommandAsync(selectSourceQuery, ("@Nom", nomSource)))
                using (var reader = await selectCommand.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        // Si la source a été trouvée, récupérer son ID
                        idSource = reader.GetInt32(0);
                    }
                    else
                    {
                        // Si aucune source n'a été trouvée, retourner -1
                        idSource = -1;
                    }
                }
            }
            catch (System.Exception)
            {
                throw;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }
                

            return idSource;
        }

        /// <summary>
        /// Récupère la liste des sources associées à un prospect.
        /// </summary>
        /// <param name="id">L'ID du prospect.</param>
        /// <returns>Une liste de chaînes de caractères contenant les noms des sources.</returns>
        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> sources = new List<string>();

            try
            {
                await _connector.Connection.OpenAsync();

                // Requête SQL pour récupérer les sources associées à un prospect spécifique
                string query = @"
                SELECT s.Nom 
                FROM sources s
                JOIN provenir p ON s.idSource = p.idSource
                WHERE p.idProspect = @idProspect;";

                // Utiliser CreateCommandAsync pour créer et exécuter la commande SQL
                using (var command = await _connector.CreateCommandAsync(query, ("@idProspect", id)))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        // Ajouter chaque source à la liste
                        sources.Add(reader.GetString(0));
                    }
                }
            }
            catch (System.Exception)
            {
                throw;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return sources;
        }
    }
}
