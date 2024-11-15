using Microsoft.Extensions.Logging;
using Model;
using MySqlConnector;
//using Microsoft.Data.Sqlite;
using Serveur.Model;
using System.Data.Common;
using System.Data;
using System.Reflection.PortableExecutable;

namespace Serveur.Data
{
    public class ProspectDAO :  IProspectDAOServeur
    {
        
        private SourceDAO sourceDAO;

        private IBDDConnector _connector = new BDDConnectorSQLite();

        public ProspectDAO()
        {
            
            sourceDAO = new SourceDAO();        
        }

        // Méthode pour Ajouter un Prospect
        public async Task<bool> AjouterProspect(Prospect prospect)
        {


            bool result = false;

            bool ouvertLocalement = false;

            
            // Vérifier si la connexion est déjà ouverte ; sinon, l'ouvrir localement
            if (_connector.Connection.State != System.Data.ConnectionState.Open)
            {
                await _connector.Connection.OpenAsync();
                ouvertLocalement = true;
            }


            string insertProspectQuery = @"INSERT INTO prospects (nom, prenom, telephone, dateImport, idStatus, adresse, codePostal, mail) 
                                           VALUES (@nom, @prenom, @telephone, @dateImport, @idStatus, @adresse, @codePostal, @mail) ON CONFLICT (telephone) DO NOTHING;";



            using (var command = await _connector.CreateCommandAsync(insertProspectQuery,
                                                         ("@nom", prospect.nom),
                                                         ("@prenom", prospect.prenom),
                                                         ("@telephone", prospect.telephone),
                                                         ("@dateImport", prospect.dateImport),
                                                         ("@idStatus", prospect.statut),
                                                         ("@adresse", prospect.adresse),
                                                         ("@codePostal", prospect.codePostal),
                                                         ("@mail", prospect.mail)))
            {
                await command.ExecuteNonQueryAsync();
            }

            await AjouterSourceProspect(prospect);

            // Fermer la connexion seulement si elle a été ouverte localement
            if (ouvertLocalement && _connector.Connection.State == System.Data.ConnectionState.Open)
            {
                await _connector.Connection.CloseAsync();
            }


            result = true;

            return result;
        }

        // Méthode pour Modifier un Prospect
        public async Task<bool> ModifierProspect(Prospect? prospect)
        {
            string requete = "UPDATE prospects SET nom = @nom, prenom = @prenom, telephone = @telephone, adresse = @adresse, codePostal = @codePostal, mail = @mail WHERE idProspect = @idProspect";
            int rowsAffected;
            using (var cmd = await _connector.CreateCommandAsync(
                requete,
                ("@nom", prospect.nom ?? (object)DBNull.Value),
                ("@prenom", prospect.prenom ?? (object)DBNull.Value),
                ("@telephone", prospect.telephone ?? (object)DBNull.Value),
                ("@adresse", prospect.adresse ?? (object)DBNull.Value),
                ("@codePostal", prospect.codePostal ?? (object)DBNull.Value),
                ("@mail", prospect.mail ?? (object)DBNull.Value),
                ("@idProspect", prospect.idProspect)))
            {
                await cmd.ExecuteNonQueryAsync();
            }

            // Delete old source associations from 'provenir'
            string deleteQuery = "DELETE FROM provenir WHERE idProspect = @idProspect";
            using (var deleteCmd = await _connector.CreateCommandAsync(deleteQuery, ("@idProspect", prospect.idProspect)))
            {
                await deleteCmd.ExecuteNonQueryAsync();
            }

            // Add new source associations
            foreach (string sourceNom in prospect.sources)
            {
                int idSource;

                // Check if the source already exists
                string selectQuery = "SELECT idSource FROM sources WHERE Nom = @sourceNom";
                using (var selectCmd = await _connector.CreateCommandAsync(selectQuery, ("@sourceNom", sourceNom)))
                {
                    object result = await selectCmd.ExecuteScalarAsync();
                    if (result != null)
                    {
                        // Source exists, retrieve its ID
                        idSource = Convert.ToInt32(result);
                    }
                    else
                    {
                        // Source does not exist, insert it into 'sources'
                        string insertSourceQuery = "INSERT INTO sources (Nom) VALUES (@sourceNom)";
                        using (var insertSourceCmd = await _connector.CreateCommandAsync(insertSourceQuery, ("@sourceNom", sourceNom)))
                        {
                            await insertSourceCmd.ExecuteNonQueryAsync();
                        }

                        // Retrieve the ID of the newly inserted source
                        string getLastIdQuery = "SELECT last_insert_rowid()";
                        using (var getLastIdCmd = await _connector.CreateCommandAsync(getLastIdQuery))
                        {
                            idSource = (int)(long)await getLastIdCmd.ExecuteScalarAsync();
                        }
                    }
                }

                // Insert association in 'provenir'
                string insertProvenirQuery = "INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource)";
                using (var insertProvenirCmd = await _connector.CreateCommandAsync(insertProvenirQuery, ("@idProspect", prospect.idProspect), ("@idSource", idSource)))
                {
                    await insertProvenirCmd.ExecuteNonQueryAsync();
                }
            }


            return true;
        }



        // Méthode pour Ajouter un Prospect à la Liste Noire
        public async Task<bool> AjouterListeNoireProspect(int prospectId)
        {
            /*
            string updateProspectQuery = @"UPDATE prospects 
                                           SET nom = NULL, prenom = NULL, idStatus = @idStatus
                                           WHERE idProspect = @idProspect";

            int rowsAffected = await adapteur.ExecuteNonQueryAsync(
                updateProspectQuery,
                ("@idStatus", 4),  // Statut 4 représente la liste noire
                ("@idProspect", prospectId)
            );

            if (rowsAffected > 0)
            {
                // Supprimer l'association avec les sources
                string deleteProvenirQuery = "DELETE FROM provenir WHERE idProspect = @idProspect";
                await adapteur.ExecuteNonQueryAsync(deleteProvenirQuery, ("@idProspect", prospectId));

                return true;
            }
            */
            return false;
        }

        // Méthode pour Retirer un Prospect de la Liste Noire
        public async Task<bool> RetirerListeNoireProspect(int id)
        {
            /*
            string updateStatusQuery = "UPDATE prospects SET idStatus = 0 WHERE idProspect = @idProspect";

            int rowsAffected = await adapteur.ExecuteNonQueryAsync(
                updateStatusQuery,
                ("@idProspect", id)
            );

            return rowsAffected > 0;*/

            return false;
        }

        /// <summary>
        /// Méthode principale pour importer plusieurs prospects avec une seule ouverture de connexion.
        /// </summary>
        public async Task<bool> ImporterProspects(List<Prospect> prospects)
        {
            bool result = false;
            //SqliteConnection conn = CreateSQLiteConn();
            try
            {
                // Ouvrir la connexion une fois pour l'importation globale
                if (_connector.Connection.State != System.Data.ConnectionState.Open)
                {
                    await _connector.Connection.OpenAsync();
                }
                
                foreach (var prospect in prospects)
                {
                    if (prospect != null) await AjouterProspect(prospect);  // Appeler `AjouterProspect` avec la même connexion
                }

                result = true;
                
            }
            finally
            {
                // Fermer la connexion après toutes les opérations, si elle a été ouverte par cette méthode
                if (_connector.Connection.State == System.Data.ConnectionState.Open)
                {
                    await _connector.Connection.CloseAsync();
                }
            }
            return result;
        }


        
        /// <summary>
        /// Récupère la liste des sources associées à un prospect.
        /// </summary>
        /// <param name="id">L'ID du prospect.</param>
        /// <returns>Une liste de chaînes de caractères contenant les noms des sources.</returns>
        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> sources = new List<string>();
            string requete = @"
                SELECT s.Nom 
                FROM sources s
                JOIN provenir p ON s.idSource = p.idSource
                JOIN prospects pr ON p.idProspect = pr.idProspect
                WHERE pr.idProspect = @idProspect;
    ";

            using (var command = await _connector.CreateCommandAsync(requete, ("@idProspect", id)))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    sources.Add(reader.GetString(0));
                }
            }

            return sources;
        }

        /// <summary>
        /// Permet de récupérer tous les prospects de la BDD.
        /// </summary>
        /// <returns>Liste de tous les prospects.</returns>
        public async Task<IEnumerable<Prospect>> RécupererTousProspects()
        {
            List<Prospect> prospects = new List<Prospect>();
            string query = "SELECT idProspect, nom, prenom, telephone, dateImport, idStatus FROM prospects";
            await _connector.Connection.OpenAsync();

            // Retrieve all prospects
            using (var command = await _connector.CreateCommandAsync(query))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var prospect = new Prospect
                    (
                        reader.GetInt32(0),
                        reader.IsDBNull(1) ? "" : reader.GetString(1),
                        reader.IsDBNull(2) ? "" : reader.GetString(2),
                        reader.GetString(3),
                        reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4),
                        reader.IsDBNull(5) ? Statut.NON_CONTACTE : (Statut)reader.GetInt32(5)
                    );
                    prospects.Add(prospect);
                }
            }

            // Retrieve all sources for prospects in a single query
            var prospectIds = prospects.Select(p => p.idProspect).ToList();
                string querySources = @"
                SELECT P.idProspect, S.Nom 
                FROM sources S 
                INNER JOIN provenir P ON S.idSource = P.idSource 
                WHERE P.idProspect IN (" + string.Join(",", prospectIds) + ")";

            using (var command = await _connector.CreateCommandAsync(querySources))
            using (var reader = await command.ExecuteReaderAsync())
            {
                var prospectSourceMap = prospects.ToDictionary(p => p.idProspect, p => p);

                while (await reader.ReadAsync())
                {
                    int idProspect = reader.GetInt32(0);
                    string sourceName = reader.GetString(1);

                    if (prospectSourceMap.ContainsKey(idProspect))
                    {
                        prospectSourceMap[idProspect].sources.Add(sourceName);
                    }
                }
            }

            return prospects.AsEnumerable();
        }


        


        /// <summary>
        /// Supprime une liste de prospects à partir de leur ID.
        /// </summary>
        public async Task<bool> SupprimerListProspects(List<int> ids)
        {
            foreach (int id in ids)
            {
                if (!await SupprimerProspect(id)) return false;
            }

                
            return true;
        }

        /// <summary>
        /// Supprime un prospect à partir de son ID et supprime les sources orphelines associées.
        /// </summary>
        public async Task<bool> SupprimerProspect(int id)
        {
            

            try
            {
                // Retrieve associated source IDs
                string queryRetrieveSources = @"SELECT idSource FROM provenir WHERE idProspect = @idProspect";
                List<int> associatedSourceIds = new List<int>();

                using (var commandRetrieveSources = await _connector.CreateCommandAsync(queryRetrieveSources, ("@idProspect", id)))
                using (var reader = await commandRetrieveSources.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        associatedSourceIds.Add(reader.GetInt32(0));
                    }
                }

                // Delete prospect's associations in "provenir"
                string queryDeleteAssociations = "DELETE FROM provenir WHERE idProspect = @idProspect";
                using (var commandDeleteAssociations = await _connector.CreateCommandAsync(queryDeleteAssociations, ("@idProspect", id)))
                {
                    await commandDeleteAssociations.ExecuteNonQueryAsync();
                }

                // Delete the prospect record
                string queryDeleteProspect = "DELETE FROM prospects WHERE idProspect = @idProspect";
                using (var commandDeleteProspect = await _connector.CreateCommandAsync(queryDeleteProspect, ("@idProspect", id)))
                {
                    await commandDeleteProspect.ExecuteNonQueryAsync();
                }

                // Check each associated source for orphan status and delete if orphaned
                foreach (var sourceId in associatedSourceIds)
                {
                    string queryCheckOrphanSource = @"SELECT COUNT(*) FROM provenir WHERE idSource = @idSource";
                    int count = 0;

                    using (var commandCheckOrphan = await _connector.CreateCommandAsync(queryCheckOrphanSource, ("@idSource", sourceId)))
                    {
                        var result = await commandCheckOrphan.ExecuteScalarAsync();
                        count = result != null ? Convert.ToInt32(result) : 0;
                    }

                    if (count == 0)
                    {
                        string queryDeleteOrphanSource = "DELETE FROM sources WHERE idSource = @idSource";
                        using (var commandDeleteOrphanSource = await _connector.CreateCommandAsync(queryDeleteOrphanSource, ("@idSource", sourceId)))
                        {
                            await commandDeleteOrphanSource.ExecuteNonQueryAsync();
                        }
                    }
                }

                
                return true;
            }
            catch
            {
                
                throw; // Rethrow the exception after rollback
            }
        }



        /*
        
        /// <summary>
        /// Ajoute des sources à un prospect.
        /// </summary>
        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {
            int idProspect = await RecupererIdProspect(prospect.telephone);

            int statusProspect = await RecupererStatutProspect(idProspect);

            int maxSource = 3;
            bool result = false;
            //Si il est pas dans la liste noire
            if (statusProspect != 4)
            {
                //Si il a un id
                if (idProspect > 0)
                {
                    //Récupération des sources que possède déjà le prospect en route pour être ajouté
                    List<string> listSourceDeProspect = await sourceDAO.RecupererSourcesDeProspect(idProspect);

                    //S'il n'a pas déjà atteint le seuil maximum de source
                    if (listSourceDeProspect.Count < maxSource)
                    {
                        string insertProvenirQuery = @"INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource) ON CONFLICT DO NOTHING";

                        //Pour chaque source qu'on veut rajouter, qui sont dans prospect.sources
                        foreach (string source in prospect.sources)
                        {
                            int idSource = await sourceDAO.InsererSourceSiInexistante(source);
                            if (idSource > 0)
                            {
                               await adapteur.ExecuteNonQueryAsync(insertProvenirQuery, ("@idProspect", idProspect), ("@idSource", idSource));

                            }
                        }
                        result = true;
                    }
                }
            }

            return result;

        }*/

        private async Task<int> RecupererStatutProspect(int id)
        {
            string query = @"SELECT idStatus FROM prospects WHERE idProspect = @idProspect";

            using (var command = await _connector.CreateCommandAsync(query, ("@idProspect", id)))
            {
                var result = await command.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }


        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {
            bool openedLocally = false;
            

            SourceDAO sourceDAO = new SourceDAO();

            // Vérifier si la connexion est déjà ouverte ; sinon, l'ouvrir localement
            if (_connector.Connection.State != System.Data.ConnectionState.Open)
            {
                await _connector.Connection.OpenAsync();
                openedLocally = true;
            }


            bool result = false;
            int maxSource = 3;
            int idProspect = await RecupererIdProspect(prospect.telephone);
            int statusProspect = await RecupererStatutProspect(idProspect);

            if (statusProspect != 4)
            {
                //Si il a un id
                if (idProspect > 0)
                {
                    //Récupération des sources que possède déjà le prospect en route pour être ajouté
                    List<string> listSourceDeProspect = await sourceDAO.RecupererSourcesDeProspect(idProspect);

                    //S'il n'a pas déjà atteint le seuil maximum de source
                    if (listSourceDeProspect.Count < maxSource)
                    {
                        string insertProvenirQuery = @"INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource) ON CONFLICT DO NOTHING";

                        //Pour chaque source qu'on veut rajouter, qui sont dans prospect.sources
                        foreach (string source in prospect.sources)
                        {
                            int idSource = await sourceDAO.InsererSourceSiInexistante(source);
                            if (idSource > 0)
                            {
                                using (var commandProvenir = await _connector.CreateCommandAsync(insertProvenirQuery,
                                                                 ("@idProspect", idProspect),
                                                                 ("@idSource", idSource)))
                                {
                                    await commandProvenir.ExecuteNonQueryAsync();
                                }


                            }
                        }
                        result = true;
                    }
                }
            }
            // Fermer la connexion seulement si elle a été ouverte localement
            if (openedLocally && _connector.Connection.State == System.Data.ConnectionState.Open)
            {
                await _connector.Connection.CloseAsync();
            }

            return result;
        }



        private async Task<int> RecupererIdProspect(string telephone)
        {
            string selectQuery = @"SELECT idProspect FROM prospects WHERE telephone = @telephone LIMIT 1";

            using (var commandSelect = await _connector.CreateCommandAsync(selectQuery, ("@telephone", telephone)))
            {
                var result = await commandSelect.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
    }
}
