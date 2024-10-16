using Microsoft.Extensions.Logging;
using Model;
using MySqlConnector;
using Serveur.Model;
using System.Data.Common;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;

namespace Serveur.Data
{
    public class ProspectDAO : BDDConnector, IProspectDAOServeur
    {
        private MySqlConnection _connection;

        public ProspectDAO()
        {
            this._connection = CreateConn();
        }

        /// <summary>
        /// Modifie un prospect existant dans la base de données.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        /// <returns>True si la modification a réussi, False sinon.</returns>
        public async Task<bool> ModifierProspect(Prospect prospect)
        {
            Prospect prospectAModifier = prospect;

            MySqlConnection conn = CreateConn();
            try
            {
                await conn.OpenAsync();

                string requete = "UPDATE Prospects SET nom = @nom, prenom = @prenom, telephone = @telephone WHERE idProspect = @idProspect";

                MySqlCommand cmd = new MySqlCommand(requete, conn);

                cmd.Parameters.AddWithValue("@nom", prospect.nom);
                cmd.Parameters.AddWithValue("@prenom", prospect.prenom);
                cmd.Parameters.AddWithValue("@telephone", prospect.telephone);
                //cmd.Parameters.AddWithValue("@idStatus", prospect.statut);
                //A voir pour sources
                cmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);

                bool resProspect = await cmd.ExecuteNonQueryAsync() > 0; //si = 1 alors true, sinon false



                string deleteQuery = "DELETE FROM provenir WHERE idProspect = @idProspect";
                MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, conn);
                deleteCmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);
                bool resSuppressionLienSources = await deleteCmd.ExecuteNonQueryAsync() > 0;
                bool resCreationLienSources = true;


                // Ajouter les nouvelles associations de sources
                foreach (string sourceNom in prospect.sources)
                {
                    // Vérifier si la source existe déjà
                    int idSource;
                    string selectQuery = "SELECT idSource FROM sources WHERE Nom = @sourceNom";
                    MySqlCommand selectCmd = new MySqlCommand(selectQuery, conn);
                    selectCmd.Parameters.AddWithValue("@sourceNom", sourceNom);
                    object result = await selectCmd.ExecuteScalarAsync();

                    if (result != null)
                    {
                        // La source existe déjà, récupérer son ID
                        idSource = Convert.ToInt32(result);
                    }
                    else
                    {
                        // La source n'existe pas, on l'ajoute à la table sources
                        string insertSourceQuery = "INSERT INTO sources (Nom) VALUES (@sourceNom)";
                        MySqlCommand insertSourceCmd = new MySqlCommand(insertSourceQuery, conn);
                        insertSourceCmd.Parameters.AddWithValue("@sourceNom", sourceNom);
                        await insertSourceCmd.ExecuteNonQueryAsync();

                        // Récupérer l'ID de la nouvelle source
                        idSource = (int)insertSourceCmd.LastInsertedId;
                    }

                    // Insérer l'association dans la table provenir
                    string insertProvenirQuery = "INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource)";
                    MySqlCommand insertProvenirCmd = new MySqlCommand(insertProvenirQuery, conn);
                    insertProvenirCmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);
                    insertProvenirCmd.Parameters.AddWithValue("@idSource", idSource);

                    // Mettre à jour resCreationLienSources si l'insertion marche pas
                    if (await insertProvenirCmd.ExecuteNonQueryAsync() <= 0)
                    {
                        resCreationLienSources = false;
                    }
                }



                return resProspect && resSuppressionLienSources && resCreationLienSources;
            }
            catch (MySqlException ex)
            {
                return false;
            }
            finally
            {
                conn.Close();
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
                catch (MySqlException ex)
                {

                }
                finally
                {
                    await conn.CloseAsync();
                }
            }

            return sources;
        }

        /// <summary>
        /// Permet de récupérer tous les prospects de la BDD
        /// </summary>
        /// <returns>Liste de tous les prospects</returns>
        public async Task<IEnumerable<Prospect>> RécupererTousProspects()
        {
            List<Prospect> prospects = new List<Prospect>();

            MySqlConnection conn = CreateConn();

            try
            {
                await conn.OpenAsync();

                // Requête SQL pour récupérer tous les prospects
                string query = "SELECT idProspect, nom, prenom, telephone, dateImport, isBlacklisted, idStatus FROM Prospects WHERE " +
                    "idProspect IS NOT NULL AND " +
                    "nom IS NOT NULL " +
                    "AND prenom IS NOT NULL " +
                    "AND telephone IS NOT NULL " +
                    "AND dateImport IS NOT NULL " +
                    "AND isBlacklisted IS NOT NULL " +
                    "AND idStatus IS NOT NULL;";

                // Créer la commande SQL
                MySqlCommand cmd = new MySqlCommand(query, conn);

                // Exécuter la commande et lire les résultats
                using (MySqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    // Parcourir les enregistrements
                    while (await reader.ReadAsync())
                    {
                        // Créer un objet Prospect pour chaque enregistrement
                        Prospect prospect = new Prospect
                        (
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            DateTime.Parse(reader.GetString(4)), // Conversion de la date
                            reader.GetBoolean(5),
                            (Statut)Enum.Parse(typeof(Statut), reader.GetInt32(6).ToString()) // Associer le statut à partir de l'ID
                        );

                        // Ajouter le prospect à la liste
                        
                        prospects.Add(prospect);
                    }
                }

                foreach (Prospect prospect in prospects)
                {
                    string query2 = "SELECT S.Nom " +
                        "FROM Sources S " +
                        "INNER JOIN Provenir P ON S.idSource = P.idSource " +
                        "WHERE P.idProspect = @idProspect;";

                    // Créer la commande SQL
                    MySqlCommand cmd2 = new MySqlCommand(query2, conn);

                    // Ajouter le paramètre
                    cmd2.Parameters.AddWithValue("@idProspect", prospect.idProspect);

                    // Exécuter la commande et lire les résultats
                    using (MySqlDataReader reader = await cmd2.ExecuteReaderAsync())
                    {
                        // Parcourir les enregistrements
                        while (await reader.ReadAsync())
                        {
                            prospect.sources.Add(reader.GetString(0));
                        }
                    }
                }
            }
            finally
            {
                if (conn != null)
                {
                    await conn.CloseAsync();
                }
            }
            return prospects.AsEnumerable();
        }

        public async Task<bool> SupprimerProspect(int prospectId)
        {

            MySqlConnection conn = CreateConn();
            // Requête SQL pour anonymiser le prospect (ne conserver que le numéro de téléphone)
            string requeteUpdateProspect = @"UPDATE Prospects 
                                            SET nom = NULL, 
                                            prenom = NULL, 
                                            dateImport = NULL, 
                                            isBlacklisted = @isBlacklisted,
                                            idStatus = NULL

                                            WHERE idProspect = @idProspect";


            // Requête SQL pour récupérer l'ID de la source liée à ce prospect
            string requeteRecupererSource = "SELECT idSource FROM Provenir WHERE idProspect = @idProspect";

            // Requête SQL pour supprimer l'association entre le prospect et la source
            string requeteSupprimerAssociation = "DELETE FROM Provenir WHERE idProspect = @idProspect";

            // Requête SQL pour vérifier s'il reste des prospects associés à la source
            string requeteVerifierAutresProspects = "SELECT COUNT(*) FROM Provenir WHERE idSource = @idSource";

            // Requête SQL pour supprimer la source de la table `Sources`
            string requeteSupprimerSource = "DELETE FROM Sources WHERE idSource = @idSource";

            using (conn)
            {
                try
                {
                    conn.Open();
                    int idSource = -1;

                    // Récupérer l'ID de la source associée à ce prospect
                    using (MySqlCommand commandRecupererSource = new MySqlCommand(requeteRecupererSource, conn))
                    {
                        commandRecupererSource.Parameters.AddWithValue("@idProspect", prospectId);

                        using (var reader = await commandRecupererSource.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                idSource = Convert.ToInt32(reader["idSource"]);
                            }
                        }
                    }



                    // Anonymiser le prospect (ne conserver que le numéro de téléphone)
                    using (MySqlCommand commandUpdateProspect = new MySqlCommand(requeteUpdateProspect, conn))
                    {
                        commandUpdateProspect.Parameters.AddWithValue("@isBlacklisted", true);    // Marquer le prospect comme blacklisté
                        commandUpdateProspect.Parameters.AddWithValue("@idProspect", prospectId); // ID du prospect à anonymiser
                        await commandUpdateProspect.ExecuteNonQueryAsync();
                    }

                    // Supprimer l'association entre le prospect et la source dans `Provenir`
                    using (MySqlCommand commandSupprimerAssociation = new MySqlCommand(requeteSupprimerAssociation, conn))
                    {
                        commandSupprimerAssociation.Parameters.AddWithValue("@idProspect", prospectId);
                        await commandSupprimerAssociation.ExecuteNonQueryAsync();
                    }

                    // Vérifier s'il reste d'autres prospects associés à cette source
                    using (MySqlCommand commandVerifierAutresProspects = new MySqlCommand(requeteVerifierAutresProspects, conn))
                    {
                        commandVerifierAutresProspects.Parameters.AddWithValue("@idSource", idSource);
                        int count = Convert.ToInt32(await commandVerifierAutresProspects.ExecuteScalarAsync());

                        if (count == 0) // S'il ne reste aucun autre prospect pour cette source
                        {
                            // Supprimer la source de la table `Sources`
                            using (MySqlCommand commandSupprimerSource = new MySqlCommand(requeteSupprimerSource, conn))
                            {
                                commandSupprimerSource.Parameters.AddWithValue("@idSource", idSource);
                                int rowsAffected = await commandSupprimerSource.ExecuteNonQueryAsync();

                                if (rowsAffected > 0)
                                {
                                    Console.WriteLine($"La source avec ID {idSource} a été supprimée car le prospect était le dernier associé.");
                                }
                            }
                        }
                    }

                    Console.WriteLine($"Le prospect avec ID {prospectId} a été anonymisé et l'association avec la source supprimée.");

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors de la mise à jour du prospect avec ID {prospectId}: {ex.Message}");

                }

                return true;
            }
        }


        /// <summary>
        /// Méthode pour ajouter un prospect individuellement. Elle gère l'ouverture/fermeture de la connexion si nécessaire.
        /// </summary>
        public async Task<bool> AjouterProspect(Prospect prospect)
        {

            //MySqlConnection conn = CreateConn();
            bool result = false;

            // Variable pour suivre si la connexion a été ouverte localement
            bool openedLocally = false;

            try
            {
                // Vérifier si la connexion est déjà ouverte ; sinon, l'ouvrir localement
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                    openedLocally = true;
                }

                List<int> idSources = new List<int>();

                // 1. Insérer la source si elle n'existe pas encore
                foreach (string source in prospect.sources)
                {
                    idSources.Add(await InsererSourceSiInexistante(_connection, source));
                }

                // 2. Insérer le prospect dans la table `Prospects` seulement s'il n'existe pas (basé sur le téléphone)
                string insertProspectQuery = @"INSERT IGNORE INTO Prospects (nom, prenom, telephone, dateImport, isBlacklisted, idStatus) 
                                           VALUES (@nom, @prenom, @telephone, @dateImport, @estBloque, @idStatus);";

                using (var command = new MySqlCommand(insertProspectQuery, _connection))
                {
                    // Ajouter les paramètres à la commande SQL
                    command.Parameters.AddWithValue("@nom", prospect.nom);
                    command.Parameters.AddWithValue("@prenom", prospect.prenom);
                    command.Parameters.AddWithValue("@telephone", prospect.telephone);
                    command.Parameters.AddWithValue("@dateImport", prospect.dateImport);
                    command.Parameters.AddWithValue("@estBloque", prospect.estBloque);
                    command.Parameters.AddWithValue("@idStatus", prospect.statut);

                    // Exécuter l'insertion. Si le prospect existe déjà (numéro unique), cette commande sera ignorée.
                    await command.ExecuteNonQueryAsync();
                }

                // 3. Récupérer l'ID du prospect s'il a été inséré (ou qu'il existait déjà)
                int idProspect = await RecupererIdProspect(_connection, prospect.telephone);
                if (idProspect > 0)
                {
                    // 4. Associer le prospect à la source dans la table `Provenir`
                    string insertProvenirQuery = @"INSERT IGNORE INTO Provenir (idProspect, idSource) 
                                               VALUES (@idProspect, @idSource)";

                    foreach (int idSource in idSources)
                    {
                        using (var commandProvenir = new MySqlCommand(insertProvenirQuery, _connection))
                        {
                            commandProvenir.Parameters.AddWithValue("@idProspect", idProspect);
                            commandProvenir.Parameters.AddWithValue("@idSource", idSource);

                            // Exécuter la commande d'insertion dans Provenir
                            await commandProvenir.ExecuteNonQueryAsync();
                        }
                    }
                }

                result = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout du prospect : {ex.Message}");
            }
            finally
            {
                // Fermer la connexion seulement si elle a été ouverte localement
                if (openedLocally && _connection.State == System.Data.ConnectionState.Open)
                {
                    _connection.Close();
                }
            }

            return result;
        }





        /// <summary>
        /// Insère la source dans la table `Sources` si elle n'existe pas, et retourne son ID.
        /// Utilise `INSERT IGNORE` pour éviter d'insérer des doublons.
        /// </summary>
        /// <param name="conn">Connexion à la base de données</param>
        /// <param name="transaction">Transaction en cours</param>
        /// <param name="nomSource">Nom de la source à insérer</param>
        /// <returns>ID de la source existante ou nouvellement créée</returns>
        private async Task<int> InsererSourceSiInexistante(MySqlConnection conn,string nomSource)
        {
            // Insérer la source si elle n'existe pas encore avec `INSERT IGNORE`
            string insertSourceQuery = @"INSERT IGNORE INTO Sources (Nom) VALUES (@Nom);";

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
        /// Méthode principale pour importer plusieurs prospects avec une seule ouverture de connexion.
        /// </summary>
        public async Task<bool> ImporterProspects(List<Prospect> prospects)
        {
            bool result = false;

            try
            {
                // Ouvrir la connexion une fois pour l'importation globale
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                foreach (var prospect in prospects)
                {
                    if(prospect != null) await AjouterProspect(prospect);  // Appeler `AjouterProspect` avec la même connexion
                }

                result = true;
                Console.WriteLine("Tous les prospects ont été insérés avec succès dans la base de données.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'insertion des prospects : {ex.Message}");
            }
            finally
            {
                // Fermer la connexion après toutes les opérations, si elle a été ouverte par cette méthode
                if (_connection.State == System.Data.ConnectionState.Open)
                {
                    await _connection.CloseAsync();
                }
            }

            return result;
        }

        /// <summary>
        /// Récupère l'ID du prospect basé sur le numéro de téléphone.
        /// </summary>
        private async Task<int> RecupererIdProspect(MySqlConnection conn, string telephone)
        {
            string selectQuery = @"SELECT idProspect FROM Prospects WHERE telephone = @telephone LIMIT 1";

            using (var commandSelect = new MySqlCommand(selectQuery, _connection))
            {
                commandSelect.Parameters.AddWithValue("@telephone", telephone);
                var result = await commandSelect.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        /// <summary>
        /// Méthode pour ajouter les sources à un prospect si il existe déjà
        /// </summary>
        /// <param name="idProspect">L'ID du prospect à qui on va rajouter les sources</param>
        /// <param name="sources">La liste des sources à ajouter au prospect</param>
        /// <returns>True si l'ajout a réussi, sinon False</returns>
        public async Task<bool> AjouterSourceProspectExistant(Prospect prospect)
        {
            await _connection.OpenAsync();

            int idProspect = await RecupererIdProspect(_connection, prospect.telephone);
            List<string> sources = prospect.sources;
            bool result = false;

            if (idProspect > 0)
            {
                string insertProvenirQuery = @"INSERT IGNORE INTO Provenir (idProspect, idSource) 
                                        VALUES (@idProspect, @idSource)";
                foreach (string source in sources)
                {
                    int idSource = await InsererSourceSiInexistante(_connection, source);
                    if (idSource > 0)
                    {
                        using (var commandProvenir = new MySqlCommand(insertProvenirQuery, _connection))
                        {
                            commandProvenir.Parameters.AddWithValue("@idProspect", idProspect);
                            commandProvenir.Parameters.AddWithValue("@idSource", idSource);

                            await commandProvenir.ExecuteNonQueryAsync();
                        }
                    }
                }
                result = true;
                await _connection.CloseAsync();
            }
            return result;
        }
    } 
}
