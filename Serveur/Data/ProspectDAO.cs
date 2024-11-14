using Microsoft.Extensions.Logging;
using Model;
using MySqlConnector;
using Microsoft.Data.Sqlite;
using Serveur.Model;
using System.Data.Common;
using System.Data;
using System.Reflection.PortableExecutable;

namespace Serveur.Data
{
    public class ProspectDAO :  IProspectDAOServeur
    {
        private IBDDAdapteur adapteur;
        private SourceDAO sourceDAO;

        public ProspectDAO()
        {
            adapteur = new AdapteurSQLite();
            sourceDAO = new SourceDAO();        
        }

        // Méthode pour Ajouter un Prospect
        public async Task<bool> AjouterProspect(Prospect prospect)
        {
            string insertProspectQuery = @"INSERT INTO prospects (nom, prenom, telephone, dateImport, idStatus, adresse, codePostal, mail) 
                                           VALUES (@nom, @prenom, @telephone, @dateImport, @idStatus, @adresse, @codePostal, @mail) ON CONFLICT (telephone) DO NOTHING;";

            await adapteur.ExecuteNonQueryAsync(
                insertProspectQuery,
                ("@nom", prospect.nom),
                ("@prenom", prospect.prenom),
                ("@telephone", prospect.telephone),
                ("@dateImport", prospect.dateImport),
                ("@idStatus", prospect.statut),
                ("@adresse", prospect.adresse),
                ("@codePostal", prospect.codePostal),
                ("@mail", prospect.mail)
            );

           

            
                

              await AjouterSourceProspect(prospect);
            

            return false;
        }

        // Méthode pour Modifier un Prospect
        public async Task<bool> ModifierProspect(Prospect prospect)
        {
            string updateProspectQuery = "UPDATE prospects SET nom = @nom, prenom = @prenom, telephone = @telephone WHERE idProspect = @idProspect";

            int rowsAffected = await adapteur.ExecuteNonQueryAsync(
                updateProspectQuery,
                ("@nom", prospect.nom ?? (object)DBNull.Value),
                ("@prenom", prospect.prenom ?? (object)DBNull.Value),
                ("@telephone", prospect.telephone ?? (object)DBNull.Value),
                ("@idProspect", prospect.idProspect)
            );

            if (rowsAffected > 0)
            {
                // Supprimer les anciennes associations de sources
                string deleteProvenirQuery = "DELETE FROM provenir WHERE idProspect = @idProspect";
                await adapteur.ExecuteQueryAsync(deleteProvenirQuery, ("@idProspect", prospect.idProspect));

                // Ajouter les nouvelles associations de sources
                return await AjouterSourceProspect(prospect);
            }

            return false;
        }

       

        // Méthode pour Ajouter un Prospect à la Liste Noire
        public async Task<bool> AjouterListeNoireProspect(int prospectId)
        {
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

            return false;
        }

        // Méthode pour Retirer un Prospect de la Liste Noire
        public async Task<bool> RetirerListeNoireProspect(int id)
        {
            string updateStatusQuery = "UPDATE prospects SET idStatus = 0 WHERE idProspect = @idProspect";

            int rowsAffected = await adapteur.ExecuteNonQueryAsync(
                updateStatusQuery,
                ("@idProspect", id)
            );

            return rowsAffected > 0;
        }

        /// <summary>
        /// Méthode principale pour importer plusieurs prospects avec une seule ouverture de connexion.
        /// </summary>
        public async Task<bool> ImporterProspects(List<Prospect> prospects)
        {
            bool result = false;
            //SqliteConnection conn = CreateSQLiteConn();
            try
            {/*
                // Ouvrir la connexion une fois pour l'importation globale
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }
                */
                foreach (var prospect in prospects)
                {
                    if (prospect != null) await AjouterProspect(prospect);  // Appeler `AjouterProspect` avec la même connexion
                }

                result = true;
                
            }
            finally
            {
                /*
                // Fermer la connexion après toutes les opérations, si elle a été ouverte par cette méthode
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }*/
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

            using (var reader = await adapteur.ExecuteQueryAsync(requete, ("@idProspect", id)))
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

            using (var reader = await adapteur.ExecuteQueryAsync(query))
            {
                while (await reader.ReadAsync())
                {
                    Prospect prospect = new Prospect
                    (
                        reader.GetInt32(0),
                        reader.IsDBNull(1) ? "" : reader.GetString(1),
                        reader.IsDBNull(2) ? "" : reader.GetString(2),
                        reader.GetString(3),
                        reader.IsDBNull(4) ? DateTime.MinValue : DateTime.Parse(reader.GetString(4)),
                        reader.IsDBNull(5) ? Statut.NON_CONTACTE : (Statut)reader.GetInt32(5)
                    );
                    prospects.Add(prospect);
                }
            }

            // Récupérer les sources pour chaque prospect
            foreach (var prospect in prospects)
            {
                string query2 = "SELECT S.Nom FROM sources S INNER JOIN provenir P ON S.idSource = P.idSource WHERE P.idProspect = @idProspect;";
                using (var reader = await adapteur.ExecuteQueryAsync(query2, ("@idProspect", prospect.idProspect)))
                {
                    while (await reader.ReadAsync())
                    {
                        prospect.sources.Add(reader.GetString(0));
                    }
                }
            }

            return prospects.AsEnumerable();
        }


        private async Task<int> RecupererStatutProspect(int id)
        {
            string query = @"SELECT idStatus FROM prospects WHERE idProspect = @idProspect";
            /*
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@idProspect", id);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());*/
            int idStatus = 0;
            var reader = await adapteur.ExecuteQueryAsync(query, ("@idProspect", id));
            if(await reader.ReadAsync())
            {
                idStatus =  reader["idStatus"] != DBNull.Value ? Convert.ToInt32(reader["idStatus"]) : 0;
            }

            return idStatus;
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
        /// Supprime un prospect à partir de son ID.
        /// </summary>
        public async Task<bool> SupprimerProspect(int id)
        {
            // Requête pour récupérer les IDs de sources associées avant suppression
            string requeteRecupererSources = @"
        SELECT idSource 
        FROM provenir 
        WHERE idProspect = @idProspect";

            List<int> sourcesAssociees = new List<int>();

            // Récupère toutes les sources associées à ce prospect avant suppression
            using (var reader = await adapteur.ExecuteQueryAsync(requeteRecupererSources, ("@idProspect", id)))
            {
                while (await reader.ReadAsync())
                {
                    sourcesAssociees.Add(reader.GetInt32(0));
                }
            }

            // Supprime les associations du prospect dans la table provenir
            string requeteSupprimerAssociations = "DELETE FROM provenir WHERE idProspect = @idProspect";
            await adapteur.ExecuteNonQueryAsync(requeteSupprimerAssociations, ("@idProspect", id));

            // Supprime le prospect de la table prospects
            string requeteSupprimerProspect = "DELETE FROM prospects WHERE idProspect = @idProspect";
            await adapteur.ExecuteNonQueryAsync(requeteSupprimerProspect, ("@idProspect", id));

            // Vérifie chaque source associée pour savoir si elle est orpheline et doit être supprimée
            foreach (var idSource in sourcesAssociees)
            {
                // Requête pour compter les associations restantes pour cette source
                string requeteVerifierSourceOrpheline = @"
            SELECT COUNT(*) 
            FROM provenir 
            WHERE idSource = @idSource";

                int count = 0;

                // Exécute la requête pour obtenir le nombre d'associations restantes
                using (var reader = await adapteur.ExecuteQueryAsync(requeteVerifierSourceOrpheline, ("@idSource", idSource)))
                {
                    if (await reader.ReadAsync())
                    {
                        count = reader.GetInt32(0);
                    }
                }

                // Si la source est orpheline, la supprimer de la table sources
                if (count == 0)
                {
                    string requeteSupprimerSource = "DELETE FROM sources WHERE idSource = @idSource";
                    await adapteur.ExecuteNonQueryAsync(requeteSupprimerSource, ("@idSource", idSource));
                }
            }

            return true;
        }

       

        
        /// <summary>
        /// Ajoute des sources à un prospect.
        /// </summary>
        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {/*
          * 
          * 
          * 
         
            foreach(string source in prospect.sources)
            {
                int idSource = await sourceDAO.InsererSourceSiInexistante(source);
                if (idSource > 0)
                {
                    string insertProvenirQuery = @"INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource) ON CONFLICT DO NOTHING";
                    await adapteur.ExecuteNonQueryAsync(insertProvenirQuery, ("@idProspect", prospect.idProspect), ("@idSource", idSource));
                }
            }
            return true;
            
            // Variable pour suivre si la connexion a été ouverte localement
            bool openedLocally = false;
            SqliteConnection conn = CreateSQLiteConn();
            SourceDAO sourceDAO = new SourceDAO();
            // Vérifier si la connexion est déjà ouverte ; sinon, l'ouvrir localement
            if (conn.State != System.Data.ConnectionState.Open)
            {
                await conn.OpenAsync();
                openedLocally = true;
            }

            //récupère l'id et les sources du prospect.
            int idProspect = await RecupererIdProspect(conn, prospect.telephone);*/

            


            int idProspect = await RecupererIdProspect(prospect.telephone);

            int statusProspect = await RecupererStatutProspect(idProspect);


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

                                /*
                                using (var commandProvenir = new SqliteCommand(insertProvenirQuery, conn))
                                {
                                    commandProvenir.Parameters.AddWithValue("@idProspect", idProspect);
                                    commandProvenir.Parameters.AddWithValue("@idSource", idSource);

                                    await commandProvenir.ExecuteNonQueryAsync();
                                }*/
                            }
                        }
                        result = true;
                    }
                }
            }

            return result;

        }
        private async Task<int> RecupererIdProspect(string telephone)
        {
            string selectQuery = @"SELECT idProspect FROM prospects WHERE telephone = @telephone LIMIT 1";

            int result = 0; // Initialisation par défaut
            using (var reader = await adapteur.ExecuteQueryAsync(selectQuery, ("@telephone", telephone)))
            {
                if (await reader.ReadAsync())
                {
                    result = reader["idProspect"] != DBNull.Value ? Convert.ToInt32(reader["idProspect"]) : 0;
                }
            }

            return result;
        }
    }
}
