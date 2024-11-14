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
            string insertProspectQuery = @"INSERT INTO prospects (nom, prenom, telephone, dateImport, idStatus) 
                                           VALUES (@nom, @prenom, @telephone, @dateImport, @idStatus) 
                                           ON CONFLICT (telephone) DO NOTHING;";

            int rowsAffected = await adapteur.ExecuteNonQueryAsync(
                insertProspectQuery,
                ("@nom", prospect.nom),
                ("@prenom", prospect.prenom),
                ("@telephone", prospect.telephone),
                ("@dateImport", prospect.dateImport),
                ("@idStatus", prospect.statut)
            );

            // 2. Insérer le prospect dans la table `Prospects` seulement s'il n'existe pas (basé sur le téléphone)
            string insertProspectQuery = @"INSERT INTO prospects (nom, prenom, telephone, dateImport, idStatus, adresse, codePostal, mail) 
                                           VALUES (@nom, @prenom, @telephone, @dateImport, @idStatus, @adresse, @codePostal, @mail) ON CONFLICT (telephone) DO NOTHING;";

            using (var command = new SqliteCommand(insertProspectQuery, conn))
            {
                // Ajouter les paramètres à la commande SQL
                command.Parameters.AddWithValue("@nom", prospect.nom);
                command.Parameters.AddWithValue("@prenom", prospect.prenom);
                command.Parameters.AddWithValue("@telephone", prospect.telephone);
                command.Parameters.AddWithValue("@dateImport", prospect.dateImport);
                command.Parameters.AddWithValue("@idStatus", prospect.statut);
                command.Parameters.AddWithValue("@adresse", prospect.adresse);
                command.Parameters.AddWithValue("@codePostal", prospect.codePostal);
                command.Parameters.AddWithValue("@mail", prospect.mail);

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
                await adapteur.ExecuteNonQueryAsync(deleteProvenirQuery, ("@idProspect", prospect.idProspect));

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

        /// <summary>
        /// Supprime une liste de prospects à partir de leur ID.
        /// </summary>
        public async Task<bool> SupprimerListProspects(List<int> ids)
        {
            foreach (int id in ids)
            {
                if (!await SupprimerProspect(id)) return false;
            }

                // 2. Insérer le prospect dans la table `Prospects` seulement s'il n'existe pas (basé sur le téléphone)
                string insertProspectQuery = @"INSERT INTO prospects (nom, prenom, telephone, dateImport, idStatus, adresse, codePostal, mail) 
                                           VALUES (@nom, @prenom, @telephone, @dateImport, @idStatus, @adresse, @codePostal, @mail) ON CONFLICT (telephone) DO NOTHING;";

                using (var command = new SqliteCommand(insertProspectQuery, conn))
                {
                    // Ajouter les paramètres à la commande SQL
                    command.Parameters.AddWithValue("@nom", prospect.nom);
                    command.Parameters.AddWithValue("@prenom", prospect.prenom);
                    command.Parameters.AddWithValue("@telephone", prospect.telephone);
                    command.Parameters.AddWithValue("@dateImport", prospect.dateImport);
                    command.Parameters.AddWithValue("@idStatus", prospect.statut);
                    command.Parameters.AddWithValue("@adresse", prospect.adresse);
                    command.Parameters.AddWithValue("@codePostal", prospect.codePostal);
                    command.Parameters.AddWithValue("@mail", prospect.mail);




                    // Exécuter l'insertion. Si le prospect existe déjà (numéro unique), cette commande sera ignorée.
                    await command.ExecuteNonQueryAsync();
                }
            return true;
        }

        /// <summary>
        /// Supprime un prospect à partir de son ID.
        /// </summary>
        public async Task<bool> SupprimerProspect(int id)
        {
            string requeteSupprimerAssociations = "DELETE FROM provenir WHERE idProspect = @idProspect";
            await adapteur.ExecuteNonQueryAsync(requeteSupprimerAssociations, ("@idProspect", id));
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
            int idProspect = await RecupererIdProspect(conn, prospect.telephone);
            int statusProspect = await RecupererStatutProspect(conn, idProspect);

            int maxSource = 3;

            bool result = false;
            //Si il est pas dans la liste noire
            if(statusProspect != 4)
            {
                //Si il a un id
                if (idProspect > 0)
                {
                    //Récupération des sources que possède déjà le prospect en route pour être ajouté
                    List<string> listSourceDeProspect = await sourceDAO.RecupererSourcesDeProspect(idProspect);

                    //S'il n'a pas déjà atteint le seuil maximum de source
                    if(listSourceDeProspect.Count < maxSource)
                    {
                        string insertProvenirQuery = @"INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource) ON CONFLICT DO NOTHING";

                        //Pour chaque source qu'on veut rajouter, qui sont dans prospect.sources
                        foreach (string source in prospect.sources)
                        {
                            int idSource = await sourceDAO.InsererSourceSiInexistante(source);
                            if (idSource > 0)
                            {
                                using (var commandProvenir = new SqliteCommand(insertProvenirQuery, conn))
                                {
                                    commandProvenir.Parameters.AddWithValue("@idProspect", idProspect);
                                    commandProvenir.Parameters.AddWithValue("@idSource", idSource);

                                    await commandProvenir.ExecuteNonQueryAsync();
                                }
                            }
                        }
                        result = true;
                    }
                }
            }
            int idProspect = await RecupererIdProspect(prospect.telephone);
            if (idProspect > 0)
            {
                string insertProvenirQuery = @"INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource) ON CONFLICT DO NOTHING";
                foreach (string source in prospect.sources)
                {
                    int idSource = await new SourceDAO().InsererSourceSiInexistante(source);
                    if (idSource > 0)
                    {
                        await adapteur.ExecuteNonQueryAsync(insertProvenirQuery, ("@idProspect", idProspect), ("@idSource", idSource));
                    }
                }
                return true;
            }
            return false;
        }
                        int idSource = await sourceDAO.InsererSourceSiInexistante(source);
                        if (idSource > 0)
                        {
                            using (var commandProvenir = new SqliteCommand(insertProvenirQuery, conn))
                            {
                                commandProvenir.Parameters.AddWithValue("@idProspect", idProspect);
                                commandProvenir.Parameters.AddWithValue("@idSource", idSource);

                                await commandProvenir.ExecuteNonQueryAsync();
                            }
                        }
                    }
                    result = true;
                }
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
