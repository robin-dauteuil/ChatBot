using Microsoft.Extensions.Logging;
using Model;
using MySqlConnector;
using Microsoft.Data.Sqlite;
using Serveur.Model;
using System.Data.Common;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;
using System.Data;
using Serveur.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Serveur.Data
{
    public class ProspectDAO : BDDConnector, IProspectDAOServeur
    {
        public ProspectDAO()
        {
        }

        /// <summary>
        /// Modifie un prospect existant dans la base de données.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        /// <returns>True si la modification a réussi, False sinon.</returns>
        public async Task<bool> ModifierProspect(Prospect prospect)
        {
            Prospect prospectAModifier = prospect;
            SqliteConnection conn = CreateSQLiteConn();
            try
            {
                await conn.OpenAsync();

                // Mettre à jour les informations du prospect
                string requete = "UPDATE prospects SET nom = @nom, prenom = @prenom, telephone = @telephone, adresse = @adresse, codePostal = @codePostal, mail = @mail WHERE idProspect = @idProspect";
                SqliteCommand cmd = new SqliteCommand(requete, conn);
                cmd.Parameters.AddWithValue("@nom", prospect.nom ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@prenom", prospect.prenom ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@telephone", prospect.telephone ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@adresse", prospect.adresse ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@codePostal", prospect.codePostal ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@mail", prospect.mail ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);
                bool resProspect = await cmd.ExecuteNonQueryAsync() > 0;

                // Supprimer les anciennes associations de sources (si elles existent)
                string deleteQuery = "DELETE FROM provenir WHERE idProspect = @idProspect";
                SqliteCommand deleteCmd = new SqliteCommand(deleteQuery, conn);
                deleteCmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);
                await deleteCmd.ExecuteNonQueryAsync();

                // Ajouter les nouvelles associations de sources
                foreach (string sourceNom in prospect.sources)
                {
                    // Vérifier si la source existe deja
                    int idSource;
                    string selectQuery = "SELECT idSource FROM sources WHERE Nom = @sourceNom";
                    SqliteCommand selectCmd = new SqliteCommand(selectQuery, conn);
                    selectCmd.Parameters.AddWithValue("@sourceNom", sourceNom);
                    object result = await selectCmd.ExecuteScalarAsync();

                    if (result != null)
                    {
                        // La source existe déjà, récuperer son ID
                        idSource = Convert.ToInt32(result);
                    }
                    else
                    {
                        // La source n'existe pas, on l'ajoute a la table sources
                        string insertSourceQuery = "INSERT INTO sources (Nom) VALUES (@sourceNom)";
                        SqliteCommand insertSourceCmd = new SqliteCommand(insertSourceQuery, conn);
                        insertSourceCmd.Parameters.AddWithValue("@sourceNom", sourceNom);
                        await insertSourceCmd.ExecuteNonQueryAsync();

                        // Récuperer l'ID de la nouvelle source
                        string getLastIdQuery = "SELECT last_insert_rowid()";
                        SqliteCommand getLastIdCmd = new SqliteCommand(getLastIdQuery, conn);
                        idSource = (int)(long)await getLastIdCmd.ExecuteScalarAsync();
                    }

                    // Inserer l'association dans la table provenir
                    string insertProvenirQuery = "INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource)";
                    SqliteCommand insertProvenirCmd = new SqliteCommand(insertProvenirQuery, conn);
                    insertProvenirCmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);
                    insertProvenirCmd.Parameters.AddWithValue("@idSource", idSource);
                    await insertProvenirCmd.ExecuteNonQueryAsync();
                }

                return true;
            }
            finally
            {
                await conn.CloseAsync();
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

            using (SqliteConnection conn = CreateSQLiteConn())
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

                    using (SqliteCommand cmd = new SqliteCommand(requete, conn))
                    {
                        cmd.Parameters.AddWithValue("@idProspect", id);

                        using (SqliteDataReader reader = await cmd.ExecuteReaderAsync())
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

        /// <summary>
        /// Permet de récupérer tous les prospects de la BDD
        /// </summary>
        /// <returns>Liste de tous les prospects</returns>
        public async Task<IEnumerable<Prospect>> RécupererTousProspects()
        {
            List<Prospect> prospects = new List<Prospect>();

            SqliteConnection conn = CreateSQLiteConn();

            try
            {
                await conn.OpenAsync();

                // Requête SQL pour récupérer tous les prospects
                string query = "SELECT idProspect, nom, prenom, telephone, dateImport, adresse, codePostal, mail, idStatus FROM prospects";


                // Créer la commande SQL
                SqliteCommand cmd = new SqliteCommand(query, conn);

                // Exécuter la commande et lire les résultats
                using (SqliteDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    // Parcourir les enregistrements
                    while (await reader.ReadAsync())
                    {
                        // Créer un objet Prospect pour chaque enregistrement
                        Prospect prospect = new Prospect
                        (
                            reader.GetInt32(0),
                            reader.IsDBNull(1) ? "" : reader.GetString(1),
                            reader.IsDBNull(2) ? "" : reader.GetString(2),
                            reader.GetString(3),
                            reader.IsDBNull(4) ? DateTime.MinValue : DateTime.Parse(reader.GetString(4)), // Conversion de la date
                            reader.IsDBNull(5) ? "" : reader.GetString(5),
                            reader.IsDBNull(6) ? "" : reader.GetString(6),
                            reader.IsDBNull(7) ? "" : reader.GetString(7),
                            reader.IsDBNull(8) ? Statut.NON_CONTACTE : (Statut)reader.GetInt32(8) // Associer le statut à partir de l'ID,
                                                                                                  // si c'est null on prend NON_CONTACTE
                        );

                        // Ajouter le prospect à la liste

                        prospects.Add(prospect);
                    }
                }

                foreach (Prospect prospect in prospects)
                {
                    string query2 = "SELECT S.Nom " +
                        "FROM sources S " +
                        "INNER JOIN provenir P ON S.idSource = P.idSource " +
                        "WHERE P.idProspect = @idProspect;";

                    // Créer la commande SQL
                    SqliteCommand cmd2 = new SqliteCommand(query2, conn);

                    // Ajouter le paramètre
                    cmd2.Parameters.AddWithValue("@idProspect", prospect.idProspect);

                    // Exécuter la commande et lire les résultats
                    using (SqliteDataReader reader = await cmd2.ExecuteReaderAsync())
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

        public async Task<bool> AjouterListeNoireProspect(int prospectId)
        {
            bool result = false;
            SqliteConnection conn = CreateSQLiteConn();

            try
            {
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                // Récupérer le prospect depuis la base de données
                string requeteProspect = "SELECT nom, prenom, telephone, dateImport, adresse, codePostal, mail FROM prospects WHERE idProspect = @idProspect";
                Prospect prospect = new Prospect();
                using (SqliteCommand commandRecupererProspect = new SqliteCommand(requeteProspect, conn))
                {
                    commandRecupererProspect.Parameters.AddWithValue("@idProspect", prospectId);

                    using (var reader = await commandRecupererProspect.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            prospect.nom = reader["nom"] != DBNull.Value ? reader["nom"].ToString() : null;
                            prospect.prenom = reader["prenom"] != DBNull.Value ? reader["prenom"].ToString() : null;
                            prospect.telephone = reader["telephone"].ToString();
                            prospect.dateImport = DateTime.Parse(reader["dateImport"].ToString());
                            prospect.adresse = reader["adresse"] != DBNull.Value ? reader["adresse"].ToString() : null;
                            prospect.codePostal = reader["codePostal"] != DBNull.Value ? reader["codePostal"].ToString() : null;
                            prospect.mail = reader["mail"] != DBNull.Value ? reader["mail"].ToString() : null;
                        }
                    }
                }

                // Chiffrer les données du prospect avec AES (seulement si elles ne sont pas nulles ou vides)
                string nomChiffre = !string.IsNullOrEmpty(prospect.nom) ? ServiceChiffrement.Chiffrer(prospect.nom, prospect.telephone) : null;
                string prenomChiffre = !string.IsNullOrEmpty(prospect.prenom) ? ServiceChiffrement.Chiffrer(prospect.prenom, prospect.telephone) : null;
                string dateImportChiffre = ServiceChiffrement.Chiffrer(prospect.dateImport.ToString(), prospect.telephone); // On chiffre toujours la date
                string adresseChiffre = !string.IsNullOrEmpty(prospect.adresse) ? ServiceChiffrement.Chiffrer(prospect.adresse, prospect.telephone) : null;
                string codePostalChiffre = !string.IsNullOrEmpty(prospect.codePostal) ? ServiceChiffrement.Chiffrer(prospect.codePostal, prospect.telephone) : null;
                string mailChiffre = !string.IsNullOrEmpty(prospect.mail) ? ServiceChiffrement.Chiffrer(prospect.mail, prospect.telephone) : null;

                // Hasher le numéro de téléphone avec SHA-256
                string hashTelephone = ServiceChiffrement.HashSHA256(prospect.telephone);

                // Mettre à jour le prospect dans la base de données
                string requeteUpdateProspect = @"UPDATE prospects 
                                            SET nom = @nomChiffre, 
                                                prenom = @prenomChiffre, 
                                                telephone = @hashTelephone, 
                                                dateImport = @dateImportChiffre,
                                                adresse = @adresseChiffre,
                                                codePostal = @codePostalChiffre,
                                                mail = @mailChiffre,
                                                idStatus = @idStatus 
                                            WHERE idProspect = @idProspect";

                using (SqliteCommand commandUpdateProspect = new SqliteCommand(requeteUpdateProspect, conn))
                {
                    commandUpdateProspect.Parameters.AddWithValue("@nomChiffre", nomChiffre ?? (object)DBNull.Value);
                    commandUpdateProspect.Parameters.AddWithValue("@prenomChiffre", prenomChiffre ?? (object)DBNull.Value);
                    commandUpdateProspect.Parameters.AddWithValue("@hashTelephone", hashTelephone);
                    commandUpdateProspect.Parameters.AddWithValue("@dateImportChiffre", dateImportChiffre);
                    commandUpdateProspect.Parameters.AddWithValue("@adresseChiffre", adresseChiffre ?? (object)DBNull.Value);
                    commandUpdateProspect.Parameters.AddWithValue("@codePostalChiffre", codePostalChiffre ?? (object)DBNull.Value);
                    commandUpdateProspect.Parameters.AddWithValue("@mailChiffre", mailChiffre ?? (object)DBNull.Value);
                    commandUpdateProspect.Parameters.AddWithValue("@idStatus", 4);
                    commandUpdateProspect.Parameters.AddWithValue("@idProspect", prospectId);
                    await commandUpdateProspect.ExecuteNonQueryAsync();
                }

                result = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout du prospect à la liste noire: {ex.Message}");
            }
            finally
            {
                if (conn.State != System.Data.ConnectionState.Open)
                    await conn.CloseAsync();
            }

            return result;
        }


        /// <summary>
        /// Méthode pour ajouter un prospect individuellement. Elle gère l'ouverture/fermeture de la connexion si nécessaire.
        /// </summary>
        public async Task<bool> AjouterProspect(Prospect prospect)
        {

            //MySqlConnection conn = CreateConn();
            bool result = false;
            SqliteConnection conn = CreateSQLiteConn();
            // Variable pour suivre si la connexion a été ouverte localement
            bool ouvertLocalement = false;

            try
            {
                await conn.OpenAsync();
                // Vérifier si la connexion est déjà ouverte ; sinon, l'ouvrir localement
                if (conn.State != System.Data.ConnectionState.Open)
                {

                    ouvertLocalement = true;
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

                await AjouterSourceProspect(prospect);
                result = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout du prospect : {ex.Message}");
            }
            finally
            {
                // Fermer la connexion seulement si elle a été ouverte localement
                if (ouvertLocalement && conn.State == System.Data.ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
            }
            return result;
        }


        /// <summary>
        /// Méthode principale pour importer plusieurs prospects avec une seule ouverture de connexion.
        /// </summary>
        public async Task<bool> ImporterProspects(List<Prospect> prospects)
        {
            bool result = false;
            SqliteConnection conn = CreateSQLiteConn();
            try
            {
                // Ouvrir la connexion une fois pour l'importation globale
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                foreach (var prospect in prospects)
                {
                    if (prospect != null) await AjouterProspect(prospect);  // Appeler `AjouterProspect` avec la même connexion
                }

                result = true;
                Console.WriteLine("Tous les prospects ont été insérés avec succès dans la base de données.");
            }
            finally
            {
                // Fermer la connexion après toutes les opérations, si elle a été ouverte par cette méthode
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
            }
            return result;
        }

        /// <summary>
        /// Récupère l'ID du prospect basé sur le numéro de téléphone.
        /// </summary>
        private async Task<int> RecupererIdProspect(SqliteConnection conn, string telephone)
        {
            string selectQuery = @"SELECT idProspect FROM prospects WHERE telephone = @telephone LIMIT 1";

            using (var commandSelect = new SqliteCommand(selectQuery, conn))
            {
                commandSelect.Parameters.AddWithValue("@telephone", telephone);
                var result = await commandSelect.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private async Task<int> RecupererStatutProspect(SqliteConnection conn, int id)
        {
            string query = @"SELECT idStatus FROM prospects WHERE idProspect = @idProspect";
            SqliteCommand cmd = new SqliteCommand(query, conn);
            cmd.Parameters.AddWithValue("@idProspect", id);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task<bool> SupprimerListProspects(List<int> ids)
        {
            bool result = true;
            foreach (int id in ids)
            {
                if (!await this.SupprimerProspect(id)) { result = false; }
            }

            return result;
        }

        public async Task<bool> SupprimerProspect(int id)
        {
            SqliteConnection conn = CreateSQLiteConn();

            // Requête SQL pour supprimer le prospect de la table `Prospects`
            string requeteSupprimerProspect = "DELETE FROM prospects WHERE idProspect = @idProspect";

            // Requête SQL pour supprimer les associations du prospect dans la table `Provenir`
            string requeteSupprimerAssociations = "DELETE FROM provenir WHERE idProspect = @idProspect";

            // Requête SQL pour récupérer les IDs des sources associées au prospect
            string requeteRecupererSources = "SELECT idSource FROM provenir WHERE idProspect = @idProspect";

            // Requête SQL pour vérifier s'il reste des prospects associés à une source
            string requeteVerifierAutresProspects = "SELECT COUNT(*) FROM provenir WHERE idSource = @idSource";

            // Requête SQL pour supprimer une source de la table `Sources`
            string requeteSupprimerSource = "DELETE FROM sources WHERE idSource = @idSource";

            using (conn)
            {
                try
                {
                    await conn.OpenAsync();

                    // 3. Récupérer les IDs des sources associées au prospect
                    List<int> idSources = new List<int>();
                    using (SqliteCommand commandRecupererSources = new SqliteCommand(requeteRecupererSources, conn))
                    {
                        commandRecupererSources.Parameters.AddWithValue("@idProspect", id);
                        using (var reader = await commandRecupererSources.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                idSources.Add(reader.GetInt32(0));
                            }
                        }
                    }
                    // 1. Supprimer les associations du prospect dans la table `Provenir`
                    using (SqliteCommand commandSupprimerAssociations = new SqliteCommand(requeteSupprimerAssociations, conn))
                    {
                        commandSupprimerAssociations.Parameters.AddWithValue("@idProspect", id);
                        await commandSupprimerAssociations.ExecuteNonQueryAsync();
                    }

                    // 2. Supprimer le prospect de la table `Prospects`
                    using (SqliteCommand commandSupprimerProspect = new SqliteCommand(requeteSupprimerProspect, conn))
                    {
                        commandSupprimerProspect.Parameters.AddWithValue("@idProspect", id);
                        await commandSupprimerProspect.ExecuteNonQueryAsync();
                    }

                    

                    // 4. Vérifier si les sources doivent être supprimées
                    foreach (int idSource in idSources)
                    {
                        using (SqliteCommand commandVerifierAutresProspects = new SqliteCommand(requeteVerifierAutresProspects, conn))
                        {
                            commandVerifierAutresProspects.Parameters.AddWithValue("@idSource", idSource);
                            int count = Convert.ToInt32(await commandVerifierAutresProspects.ExecuteScalarAsync());

                            // Si aucun autre prospect n'est associé à la source, la supprimer
                            if (count == 0)
                            {
                                using (SqliteCommand commandSupprimerSource = new SqliteCommand(requeteSupprimerSource, conn))
                                {
                                    commandSupprimerSource.Parameters.AddWithValue("@idSource", idSource);
                                    bool res = await commandSupprimerSource.ExecuteNonQueryAsync() > 0;
                                }
                            }
                        }
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors de la suppression du prospect : {ex.Message}");
                    return false;
                }
                finally
                {
                    await conn.CloseAsync();
                }
            }
        }

        
        public async Task<bool> RetirerListeNoireProspect(string numTel)
        {
            SqliteConnection conn = CreateSQLiteConn();

            using (conn)
            {
                try
                {
                    await conn.OpenAsync();

                    // Hasher le numéro de téléphone avec SHA-256
                    string hashTelephone = ServiceChiffrement.HashSHA256(numTel);

                    // Vérifier si le prospect existe avec ce numéro hashé
                    string requeteVerifierProspect = "SELECT idProspect, nom, prenom, dateImport, adresse, codePostal, mail FROM prospects WHERE telephone = @hashTelephone AND idStatus = 4"; // 4 = Liste noire

                    int prospectId = -1;
                    string nomChiffre = null;
                    string prenomChiffre = null;
                    string dateImportChiffre = null;
                    string adresseChiffre = null;
                    string codePostalChiffre = null;
                    string mailChiffre = null;

                    using (SqliteCommand commandVerifierProspect = new SqliteCommand(requeteVerifierProspect, conn))
                    {
                        commandVerifierProspect.Parameters.AddWithValue("@hashTelephone", hashTelephone);
                        using (var reader = await commandVerifierProspect.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                prospectId = reader.GetInt32(0);
                                nomChiffre = reader["nom"] != DBNull.Value ? reader["nom"].ToString() : null;
                                prenomChiffre = reader["prenom"] != DBNull.Value ? reader["prenom"].ToString() : null;
                                dateImportChiffre = reader["dateImport"].ToString();
                                adresseChiffre = reader["adresse"] != DBNull.Value ? reader["adresse"].ToString() : null;
                                codePostalChiffre = reader["codePostal"] != DBNull.Value ? reader["codePostal"].ToString() : null;
                                mailChiffre = reader["mail"] != DBNull.Value ? reader["mail"].ToString() : null;
                            }
                        }
                    }

                    // Si le prospect est trouvé, déchiffrer ses données et mettre à jour la base de données
                    if (prospectId != -1)
                    {
                        // Déchiffrer les données du prospect avec AES
                        string nomClair = !string.IsNullOrEmpty(nomChiffre) ? ServiceChiffrement.Dechiffrer(nomChiffre, numTel) : null;
                        string prenomClair = !string.IsNullOrEmpty(prenomChiffre) ? ServiceChiffrement.Dechiffrer(prenomChiffre, numTel) : null;
                        string dateImportClaire = ServiceChiffrement.Dechiffrer(dateImportChiffre, numTel);
                        string adresseClaire = !string.IsNullOrEmpty(adresseChiffre) ? ServiceChiffrement.Dechiffrer(adresseChiffre, numTel) : null;
                        string codePostalClair = !string.IsNullOrEmpty(codePostalChiffre) ? ServiceChiffrement.Dechiffrer(codePostalChiffre, numTel) : null;
                        string mailClair = !string.IsNullOrEmpty(mailChiffre) ? ServiceChiffrement.Dechiffrer(mailChiffre, numTel) : null;


                        //idStatus = 0 c'est NON_CONTACTE
                        string requeteUpdateProspect = @"UPDATE prospects 
                                                SET nom = @nomClair, 
                                                    prenom = @prenomClair, 
                                                    telephone = @numTel, 
                                                    dateImport = @dateImportClaire,
                                                    adresse = @adresseClaire,
                                                    codePostal = @codePostalClair,
                                                    mail = @mailClair,
                                                    idStatus = 0 
                                                WHERE idProspect = @idProspect";

                        using (SqliteCommand commandUpdateProspect = new SqliteCommand(requeteUpdateProspect, conn))
                        {
                            commandUpdateProspect.Parameters.AddWithValue("@nomClair", nomClair ?? (object)DBNull.Value);
                            commandUpdateProspect.Parameters.AddWithValue("@prenomClair", prenomClair ?? (object)DBNull.Value);
                            commandUpdateProspect.Parameters.AddWithValue("@numTel", numTel);
                            commandUpdateProspect.Parameters.AddWithValue("@dateImportClaire", dateImportClaire);
                            commandUpdateProspect.Parameters.AddWithValue("@adresseClaire", adresseClaire ?? (object)DBNull.Value);
                            commandUpdateProspect.Parameters.AddWithValue("@codePostalClair", codePostalClair ?? (object)DBNull.Value);
                            commandUpdateProspect.Parameters.AddWithValue("@mailClair", mailClair ?? (object)DBNull.Value);
                            commandUpdateProspect.Parameters.AddWithValue("@idProspect", prospectId);
                            await commandUpdateProspect.ExecuteNonQueryAsync();
                        }
                        return true;
                    }
                    else
                    {
                        return false; // Prospect non trouvé
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors du retrait du prospect de la liste noire : {ex.Message}");
                    return false;
                }
                finally
                {
                    await conn.CloseAsync();
                }
            }
        }

        /// <summary>
        /// Méthode pour ajouter les sources à un prospect
        /// </summary>
        /// <param name="idProspect">L'ID du prospect à qui on va rajouter les sources</param>
        /// <param name="sources">La liste des sources à ajouter au prospect</param>
        /// <returns>True si l'ajout a réussi, sinon False</returns>
        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {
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

            // Fermer la connexion seulement si elle a été ouverte localement
            if (openedLocally && conn.State == System.Data.ConnectionState.Open)
            {
                await conn.CloseAsync();
            }
            return result;
        }
    }
}

