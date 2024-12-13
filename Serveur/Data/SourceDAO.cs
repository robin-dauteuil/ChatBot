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


        /// <summary>
        /// Constructeur de la classe SourceDAO.
        /// </summary>
        /// <param name="connector">connecteur à la bdd pour initialiser des DbCommand</param>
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
                        apiReponse.Message = Ressources.StringsServeur.aucuneSource;
                        apiReponse.Success = 1;
                    }
                    else
                    {
                        apiReponse.Message = Ressources.StringsServeur.sourceTrouvee;
                        apiReponse.Success = 0;
                        apiReponse.Data = sources;
                    }
                }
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


            if (_connector.Connection.State != ConnectionState.Open)
                await _connector.Connection.OpenAsync();

            string requete = @"
                SELECT s.Nom 
                FROM sources s
                JOIN provenir p ON s.idSource = p.idSource
                JOIN prospects pr ON p.idProspect = pr.idProspect
                WHERE pr.idProspect = @idProspect;
                ";

            using (var cmd = await _connector.CreateCommandAsync(requete, ("@idProspect", id)))
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    sources.Add(reader.GetString(reader.GetOrdinal("Nom")));
                }
            }
           return sources;
        }


        /// <summary>
        /// Méthode pour ajouter les sources à un prospect.
        /// </summary>
        /// <param name="prospect">Le prospect auquel les sources doivent être ajoutées.</param>
        /// <returns>True si l'ajout a réussi, sinon False.</returns>
        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {
            bool res = false;

            if (_connector.Connection.State == ConnectionState.Closed)
                await _connector.Connection.OpenAsync();


                int maxSource = 3; // Nombre maximum de sources par prospect

            // Récupération des sources existantes pour ce prospect

            List<string> listSourceDeProspect = await RecupererSourcesDeProspect(prospect.idProspect);

                // S'il n'a pas atteint le seuil maximum de sources
                if (listSourceDeProspect.Count < maxSource)
                {
                    string insertProvenirQuery = @"
                    INSERT INTO provenir (idProspect, idSource) 
                    VALUES (@idProspect, @idSource) 
                    ON CONFLICT DO NOTHING";

                    // Ajouter chaque source au prospect
                    foreach (string source in prospect.sources)
                    {
                        int idSource = await InsererSourceSiInexistante(source);
                        if (idSource > 0)
                        {
                            using (var command = await _connector.CreateCommandAsync(insertProvenirQuery,
                                ("@idProspect", prospect.idProspect),
                                ("@idSource", idSource)))
                            {
                                await command.ExecuteNonQueryAsync();
                            }
                        }
                    }

                    res = true;
                }
            

            return res;
        }
    }
}
