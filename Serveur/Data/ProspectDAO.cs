using Microsoft.Extensions.Logging;
using MySqlConnector;
//using Microsoft.Data.Sqlite;
using System.Data.Common;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;
using System.Data;
using Serveur.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Serveur.Model.Prospects;
using Serveur.Data.ConnexionBDD;
using System.Text;

namespace Serveur.Data
{
    public class ProspectDAO : IProspectDAOServeur
    {
        private string sel1;
        private string sel2;
        private IBDDConnector _connector;
        public ProspectDAO()
        {
            sel1 = "sel1";
            sel2 = "scelle2";
            _connector = new BDDConnectorSQLite();
        }


        /// <summary>
        /// Met à jour le statut d'un prospect dans la base de données.
        /// </summary>
        /// <param name="prospect">L'objet Prospect contenant l'ID et le nouveau statut.</param>
        public async Task MettreAJourStatutProspect(Prospect prospect)
        {

            string query = @"
            UPDATE Prospects
            SET idStatus = @nouveauStatut
            WHERE idProspect = @idProspect;";

            try
            {
                if (_connector.Connection.State != System.Data.ConnectionState.Open)
                    await _connector.Connection.OpenAsync();

                // Créer et configurer la commande
                using (var command = await _connector.CreateCommandAsync(query,
                    ("@idProspect", prospect.idProspect),
                    ("@nouveauStatut", (int)prospect.statut)))
                {
                    // Exécuter la commande
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour du statut du prospect : {ex.Message}");
                throw;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }
        }

        /// <summary>
        /// Modifie un prospect existant dans la base de données.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        /// <returns>True si la modification a réussi, False sinon.</returns>
        public async Task<ApiReponse> ModifierProspect(Prospect prospect)
        {
            ApiReponse apiReponse = new ApiReponse();
            try
            {
                await _connector.Connection.OpenAsync();

                // Mettre à jour les informations du prospect
                string updateQuery = @"
            UPDATE prospects 
            SET nom = @nom, prenom = @prenom, telephone = @telephone, 
                adresse = @adresse, codePostal = @codePostal, mail = @mail 
            WHERE idProspect = @idProspect";

                using (var updateCommand = await _connector.CreateCommandAsync(
                    updateQuery,
                    ("@nom", prospect.nom ?? (object)DBNull.Value),
                    ("@prenom", prospect.prenom ?? (object)DBNull.Value),
                    ("@telephone", prospect.telephone ?? (object)DBNull.Value),
                    ("@adresse", prospect.adresse ?? (object)DBNull.Value),
                    ("@codePostal", prospect.codePostal ?? (object)DBNull.Value),
                    ("@mail", prospect.mail ?? (object)DBNull.Value),
                    ("@idProspect", prospect.idProspect)))
                {
                    bool resProspect = await updateCommand.ExecuteNonQueryAsync() > 0;

                    if (!resProspect)
                    {
                        apiReponse.Success = 1;
                        apiReponse.Message = "Erreur lors de la mise à jour du prospect.";
                        return apiReponse;
                    }
                }

                // Stocker les anciennes sources
                List<string> anciennesSources = await RecupererSourcesDeProspect(prospect.idProspect);

                if (_connector.Connection.State != ConnectionState.Open) // RecupererSourcesDeProspect ferme à la fin la connexion
                    await _connector.Connection.OpenAsync();


                // Supprimer les anciennes associations de sources
                string deleteQuery = "DELETE FROM provenir WHERE idProspect = @idProspect";

                using (var deleteCommand = await _connector.CreateCommandAsync(deleteQuery, ("@idProspect", prospect.idProspect)))
                {
                    await deleteCommand.ExecuteNonQueryAsync();
                }

                // Ajouter les nouvelles associations de sources
                foreach (string sourceNom in prospect.sources)
                {
                    int idSource;

                    // Vérifier si la source existe déjà
                    string selectQuery = "SELECT idSource FROM sources WHERE Nom = @sourceNom";
                    using (var selectCommand = await _connector.CreateCommandAsync(selectQuery, ("@sourceNom", sourceNom)))
                    {
                        object result = await selectCommand.ExecuteScalarAsync();

                        if (result != null)
                        {
                            // La source existe déjà, récupérer son ID
                            idSource = Convert.ToInt32(result);
                        }
                        else
                        {
                            // La source n'existe pas, on l'ajoute à la table sources
                            string insertSourceQuery = "INSERT INTO sources (Nom) VALUES (@sourceNom)";
                            using (var insertSourceCommand = await _connector.CreateCommandAsync(insertSourceQuery, ("@sourceNom", sourceNom)))
                            {
                                await insertSourceCommand.ExecuteNonQueryAsync();
                            }

                            // Récupérer l'ID de la nouvelle source
                            string getLastIdQuery = "SELECT last_insert_rowid()";
                            using (var getLastIdCommand = await _connector.CreateCommandAsync(getLastIdQuery))
                            {
                                idSource = (int)(long)await getLastIdCommand.ExecuteScalarAsync();
                            }
                        }
                    }

                    // Insérer l'association dans la table provenir
                    string insertProvenirQuery = "INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource)";
                    using (var insertProvenirCommand = await _connector.CreateCommandAsync(
                        insertProvenirQuery,
                        ("@idProspect", prospect.idProspect),
                        ("@idSource", idSource)))
                    {
                        await insertProvenirCommand.ExecuteNonQueryAsync();
                    }
                }

                // Vérifier et supprimer les sources qui ne sont plus associées
                foreach (string ancienneSource in anciennesSources)
                {
                    if (!prospect.sources.Contains(ancienneSource))
                    {
                        // La source a été supprimée du prospect, vérifier si elle est encore utilisée
                        string selectSourceQuery = "SELECT idSource FROM sources WHERE Nom = @Nom LIMIT 1";
                        int idSource = 0;

                        using (var selectCommand = await _connector.CreateCommandAsync(selectSourceQuery, ("@Nom", ancienneSource)))
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                idSource = reader.GetInt32(0);
                            }
                        }

                        string requeteVerifierAutresProspects = "SELECT COUNT(*) FROM provenir WHERE idSource = @idSource";
                        using (var command = await _connector.CreateCommandAsync(requeteVerifierAutresProspects, ("@idSource", idSource)))
                        {
                            int count = Convert.ToInt32(await command.ExecuteScalarAsync());
                            if (count == 0)
                            {
                                // La source n'est plus utilisée, la supprimer
                                string requeteSupprimerSource = "DELETE FROM sources WHERE idSource = @idSource";
                                using (var deleteCommand = await _connector.CreateCommandAsync(requeteSupprimerSource, ("@idSource", idSource)))
                                {
                                    await deleteCommand.ExecuteNonQueryAsync();
                                }
                            }
                        }
                    }
                }

                apiReponse.Success = 0;
                apiReponse.Message = $"Le prospect {prospect.nom} {prospect.prenom} a bien été modifié.";
                return apiReponse;
            }
            catch (Exception ex)
            {
                apiReponse.Success = 2;
                apiReponse.Message = $"Erreur lors de la modification du prospect: {ex.Message}";
                return apiReponse;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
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

            try
            {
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
            }
            finally
            {
                if (_connector.Connection.State == ConnectionState.Open)
                    await _connector.Connection.CloseAsync();
            }

            return sources;
        }


        /// <summary>
        /// Permet de récupérer tous les prospects de la BDD dont l'idStatus est différent de 4.
        /// </summary>
        /// <returns>Liste de tous les prospects.</returns>
        public async Task<IEnumerable<Prospect>> RécupererTousProspects()
        {
            List<Prospect> prospects = new List<Prospect>();

            try
            {
                await _connector.Connection.OpenAsync();

                // Requête SQL pour récupérer tous les prospects dont idStatus est différent de 4
                string query = @"
                    SELECT idProspect, nom, prenom, telephone, dateImport, adresse, codePostal, mail, idStatus 
                    FROM prospects
                    WHERE idStatus != 4";

                // Création de la commande SQL
                using (var command = await _connector.CreateCommandAsync(query))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        // Créer un objet Prospect pour chaque enregistrement
                        Prospect prospect = new Prospect
                        (
                            reader.GetInt32(0),
                            reader.IsDBNull(1) ? "" : reader.GetString(1),
                            reader.IsDBNull(2) ? "" : reader.GetString(2),
                            reader.GetString(3),
                            reader.IsDBNull(4) ? DateTime.MinValue : DateTime.Parse(reader.GetString(4)),
                            reader.IsDBNull(5) ? "" : reader.GetString(5),
                            reader.IsDBNull(6) ? "" : reader.GetString(6),
                            reader.IsDBNull(7) ? "" : reader.GetString(7),
                            reader.IsDBNull(8) ? Statut.NON_CONTACTE : (Statut)reader.GetInt32(8)
                        );

                        prospects.Add(prospect);
                    }
                }

                // Charger les sources pour chaque prospect
                foreach (var prospect in prospects)
                {
                    string querySources = @"
                        SELECT S.Nom 
                        FROM sources S 
                        INNER JOIN provenir P ON S.idSource = P.idSource 
                        WHERE P.idProspect = @idProspect";

                    using (var commandSources = await _connector.CreateCommandAsync(querySources, ("@idProspect", prospect.idProspect)))
                    using (var readerSources = await commandSources.ExecuteReaderAsync())
                    {
                        while (await readerSources.ReadAsync())
                        {
                            prospect.sources.Add(readerSources.GetString(0));
                        }
                    }
                }
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return prospects.AsEnumerable();
        }



        /// <summary>
        /// Ajoute un prospect à la liste noire en chiffrant ses données sensibles et en mettant à jour son statut.
        /// </summary>
        /// <param name="prospectId">L'ID du prospect à ajouter à la liste noire.</param>
        /// <returns>True si l'opération réussit, False sinon.</returns>
        public async Task<ApiReponse> AjouterListeNoireProspect(int prospectId)
        {
            ApiReponse apiReponse = new ApiReponse();

            try
            {
                await _connector.Connection.OpenAsync();

                // Étape 1 : Récupérer les informations du prospect
                string querySelectProspect = @"
            SELECT nom, prenom, telephone, dateImport, adresse, codePostal, mail 
            FROM prospects 
            WHERE idProspect = @idProspect";

                Prospect prospect = new Prospect();

                using (var commandSelect = await _connector.CreateCommandAsync(querySelectProspect, ("@idProspect", prospectId)))
                using (var reader = await commandSelect.ExecuteReaderAsync())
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

                // Étape 2 : Chiffrer les données du prospect

                //Ajout d'un sel par constante lors du chiffrement

                string hashDonneesTel = sel1 + prospect.telephone;

                string nomChiffre = !string.IsNullOrEmpty(prospect.nom) ? ServiceChiffrement.Chiffrer(prospect.nom, hashDonneesTel) : null;
                string prenomChiffre = !string.IsNullOrEmpty(prospect.prenom) ? ServiceChiffrement.Chiffrer(prospect.prenom, hashDonneesTel) : null;
                string dateImportChiffre = ServiceChiffrement.Chiffrer(prospect.dateImport.ToString(), hashDonneesTel);
                string adresseChiffre = !string.IsNullOrEmpty(prospect.adresse) ? ServiceChiffrement.Chiffrer(prospect.adresse, hashDonneesTel) : null;
                string codePostalChiffre = !string.IsNullOrEmpty(prospect.codePostal) ? ServiceChiffrement.Chiffrer(prospect.codePostal, hashDonneesTel) : null;
                string mailChiffre = !string.IsNullOrEmpty(prospect.mail) ? ServiceChiffrement.Chiffrer(prospect.mail, hashDonneesTel) : null;

                // Hasher le numéro de téléphone avec un sel différent de celui utilisé pour le chiffrement
                string hashTelephone = ServiceChiffrement.HashSHA256(sel2 + prospect.telephone);

                // Étape 3 : Mettre à jour le prospect avec les données chiffrées et le statut de liste noire
                string queryUpdateProspect = @"
            UPDATE prospects 
            SET 
                nom = @nomChiffre,
                prenom = @prenomChiffre,
                telephone = @hashTelephone,
                dateImport = @dateImportChiffre,
                adresse = @adresseChiffre,
                codePostal = @codePostalChiffre,
                mail = @mailChiffre,
                idStatus = @idStatus
            WHERE idProspect = @idProspect";

                try
                {
                    using (var commandUpdate = await _connector.CreateCommandAsync(
                    queryUpdateProspect,
                    ("@nomChiffre", nomChiffre ?? (object)DBNull.Value),
                    ("@prenomChiffre", prenomChiffre ?? (object)DBNull.Value),
                    ("@hashTelephone", hashTelephone),
                    ("@dateImportChiffre", dateImportChiffre),
                    ("@adresseChiffre", adresseChiffre ?? (object)DBNull.Value),
                    ("@codePostalChiffre", codePostalChiffre ?? (object)DBNull.Value),
                    ("@mailChiffre", mailChiffre ?? (object)DBNull.Value),
                    ("@idStatus", 4), // 4 représente la liste noire
                    ("@idProspect", prospectId)))
                    {
                        await commandUpdate.ExecuteNonQueryAsync();
                        apiReponse.Success = 0; // Succès
                        apiReponse.Message = $"Le prospect {prospect.telephone} ({prospect.nom} {prospect.prenom}) a été ajouté à la liste noire avec succès.";
                    }
                }
                catch (Exception ex)
                {
                    apiReponse.Success = 1; // Erreur lors de la mise à jour du prospect dans la database
                    apiReponse.Message = $"Erreur lors de l'ajout du prospect à la liste noire : {ex.Message}";
                    Console.WriteLine($"Erreur lors de l'ajout du prospect à la liste noire : {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                apiReponse.Success = 2; // Erreur générale
                apiReponse.Message = $"Erreur lors de l'ajout du prospect à la liste noire, avant la tentative d'envoie en base de données : {ex.Message}";
                Console.WriteLine($"Erreur lors de l'ajout du prospect à la liste noire, avant la tentative d'envoie en base de données : {ex.Message}");
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return apiReponse;
        }



        /// <summary>
        /// Méthode pour ajouter un prospect individuellement. Elle gère l'ouverture/fermeture de la connexion si nécessaire.
        /// </summary>
        /// <param name="prospect">Le prospect à ajouter.</param>
        /// <returns>True si l'ajout a réussi, False sinon.</returns>
        /// /// <exception cref="ArgumentException">
        /// Levée si l'un des champs obligatoires (nom, prénom, telephone) est vide ou nul.
        /// </exception>
        public async Task<bool> AjouterProspect(Prospect prospect)
        {
            bool result = false;

            try
            {
                await _connector.Connection.OpenAsync();


                // Vérifier si les champs obligatoires sont valides
                if (string.IsNullOrWhiteSpace(prospect.nom))
                {
                    throw new ArgumentException("Le nom du prospect ne peut pas être vide.");
                }

                if (string.IsNullOrWhiteSpace(prospect.prenom))
                {
                    throw new ArgumentException("Le prénom du prospect ne peut pas être vide.");
                }

                if (string.IsNullOrWhiteSpace(prospect.telephone))
                {
                    throw new ArgumentException("Le prénom du prospect ne peut pas être vide.");
                }

                // Insérer le prospect dans la table `prospects` seulement s'il n'existe pas déjà (basé sur le téléphone)
                string insertProspectQuery = @"
                INSERT INTO prospects 
                (nom, prenom, telephone, dateImport, idStatus, adresse, codePostal, mail) 
                VALUES 
                (@nom, @prenom, @telephone, @dateImport, @idStatus, @adresse, @codePostal, @mail) 
                ON CONFLICT (telephone) DO NOTHING;
                ";

                using (var command = await _connector.CreateCommandAsync(
                           insertProspectQuery,
                           ("@nom", prospect.nom),
                           ("@prenom", prospect.prenom),
                           ("@telephone", prospect.telephone),
                           ("@dateImport", prospect.dateImport),
                           ("@idStatus", prospect.statut),
                           ("@adresse", prospect.adresse),
                           ("@codePostal", prospect.codePostal),
                           ("@mail", prospect.mail)))
                {
                    // Exécuter l'insertion. Si le prospect existe déjà, cette commande sera ignorée.
                    await command.ExecuteNonQueryAsync();
                }

                // Ajouter les sources associées au prospect
                await AjouterSourceProspect(prospect);

                result = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout du prospect : {ex.Message}");
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return result;
        }



        /// <summary>
        /// Méthode principale pour importer plusieurs prospects avec une seule ouverture de connexion.
        /// </summary>
        /// <param name="prospects">La liste des prospects à importer.</param>
        /// <returns>Une ApiReponse qui va indiquer le message retour par rapport a ce qui s'est passé.</returns>
        public async Task<ApiReponse> ImporterProspectsCSV(List<Prospect> prospects)
        {
            ApiReponse apiReponse = new ApiReponse();
            List<Prospect> prospectsAImporter = new List<Prospect>(prospects); // Copie de la liste pour la modifier
            StringBuilder messageRetour = new StringBuilder(); // StringBuilder pour construire le message
            int aucuneInfoCompteur = 0; // Compteur pour les prospects sans aucune information
            int prospectIgnoreCompteur = 0; // Compteur pour les prospects ignorés
            int prospectAjouteCompteur = 0; // Compteur pour les prospects ajoutés sans problème

            try
            {
                await _connector.Connection.OpenAsync();

                // Vérification des prospects et construction du message d'erreur
                foreach (var prospect in prospects)
                {
                    prospect.telephone = await formatNumTel(prospect.telephone);

                    List<string> infoManquante = new List<string>();
                    if (string.IsNullOrWhiteSpace(prospect.nom))
                        infoManquante.Add("Nom");
                    if (string.IsNullOrWhiteSpace(prospect.prenom))
                        infoManquante.Add("Prénom");
                    if (string.IsNullOrWhiteSpace(prospect.telephone))
                        infoManquante.Add("Téléphone");

                    if (infoManquante.Count > 0)
                    {
                        prospectsAImporter.Remove(prospect);
                        prospectIgnoreCompteur++;
                        if (infoManquante.Count == 3) // Aucune information présente
                        {
                            aucuneInfoCompteur++;
                        }
                        else
                        {
                            StringBuilder presentInfo = new StringBuilder();
                            if (!string.IsNullOrWhiteSpace(prospect.nom))
                                presentInfo.Append($"Nom: {prospect.nom}, ");
                            if (!string.IsNullOrWhiteSpace(prospect.prenom))
                                presentInfo.Append($"Prénom: {prospect.prenom}, ");
                            if (!string.IsNullOrWhiteSpace(prospect.telephone))
                                presentInfo.Append($"Téléphone: {prospect.telephone}, ");

                            // Enlever la dernière virgule et l'espace
                            if (presentInfo.Length > 2)
                                presentInfo.Length -= 2;

                            messageRetour.AppendLine($"Le prospect \"{presentInfo}\" a été ignoré. Informations manquantes: {string.Join(", ", infoManquante)}.");
                        }

                        apiReponse.Success = 1; // Au moins un prospect ignoré
                    }
                    else
                    {
                        prospectAjouteCompteur++;
                    }
                }


                if (aucuneInfoCompteur > 0)
                {
                    messageRetour.AppendLine($"{aucuneInfoCompteur} prospects n'ont aucune donnée dans cette importation.");
                }
                else if (prospectIgnoreCompteur > 0)
                {
                    messageRetour.AppendLine($"\nIl y a {prospectIgnoreCompteur} prospect(s) qui ont été ignoré(s) et {prospectAjouteCompteur} ajouté(s) sans problème.");
                }

                // Cas où aucun prospect n'est valide
                if (prospectsAImporter.Count == 0)
                {
                    if (apiReponse.Success != 1) // Aucun prospect ignoré, donc la liste initiale était vide
                    {
                        messageRetour.AppendLine("La liste de prospects est vide.");
                    }
                    apiReponse.Success = 2; // Aucun prospect valide
                    apiReponse.Message = messageRetour.ToString();
                    return apiReponse;
                }

                // Importation des prospects valides
                foreach (var prospect in prospectsAImporter)
                {
                    try
                    {
                        if (_connector.Connection.State != ConnectionState.Open)
                        {
                            await _connector.Connection.OpenAsync();
                        }

                        // Insérer le prospect dans la table `prospects` seulement s'il n'existe pas déjà (basé sur le téléphone)
                        string insertProspectQuery = @"
                        INSERT INTO prospects 
                        (nom, prenom, telephone, dateImport, idStatus, adresse, codePostal, mail) 
                        VALUES 
                        (@nom, @prenom, @telephone, @dateImport, @idStatus, @adresse, @codePostal, @mail) 
                        ON CONFLICT (telephone) DO NOTHING;
                        ";

                        using (var command = await _connector.CreateCommandAsync(
                            insertProspectQuery,
                            ("@nom", prospect.nom),
                            ("@prenom", prospect.prenom),
                            ("@telephone", prospect.telephone),
                            ("@dateImport", prospect.dateImport),
                            ("@idStatus", prospect.statut),
                            ("@adresse", prospect.adresse),
                            ("@codePostal", prospect.codePostal),
                            ("@mail", prospect.mail)))
                        {
                            // Exécuter l'insertion. Si le prospect existe déjà, cette commande sera ignorée.
                            await command.ExecuteNonQueryAsync();
                        }

                        // Ajouter les sources associées au prospect
                        await AjouterSourceProspect(prospect);
                    }
                    catch (Exception ex)
                    {
                        messageRetour.AppendLine($"Erreur lors de l'ajout du prospect : {prospect.nom} {prospect.prenom}. Erreur : {ex.Message}");
                        apiReponse.Success = 3; // Erreur lors de l'ajout d'un prospect
                    }
                }

                // Construction du message de réponse
                if (apiReponse.Success == 0) // Aucun problème rencontré
                {
                    messageRetour.AppendLine($"{prospectsAImporter.Count} prospects importés avec succès.");
                }
                else if (apiReponse.Success == 3) // Erreurs lors de l'ajout
                {
                    messageRetour.Insert(0, "Certains prospects n'ont pas pu être importés :\n");
                }

                apiReponse.Message = messageRetour.ToString();
            }
            catch (Exception ex)
            {
                apiReponse.Success = 4; // Erreur générale lors de l'import
                apiReponse.Message = $"Erreur générale lors de l'importation des prospects : {ex.Message}";
                Console.WriteLine("Erreur lors de l'importation des prospects depuis un fichier CSV.");
            }
            finally
            {
                if (_connector.Connection.State == ConnectionState.Open)
                {
                    await _connector.Connection.CloseAsync();
                }
            }

            return apiReponse;
        }


        private async Task<int> RecupererIdProspect(string telephone)
        {
            string selectQuery = @"SELECT idProspect FROM prospects WHERE telephone = @telephone LIMIT 1";

            using (var command = await _connector.CreateCommandAsync(selectQuery, ("@telephone", telephone)))
            {
                var result = await command.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }


        private async Task<int> RecupererStatutProspect(int id)
        {
            string query = @"SELECT idStatus FROM prospects WHERE idProspect = @idProspect";

            using (var command = await _connector.CreateCommandAsync(query, ("@idProspect", id)))
            {
                var result = await command.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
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

        /// <summary>
        /// Supprime un prospect de la base de données.
        /// </summary>
        /// <param name="id">L'ID du prospect à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public async Task<bool> SupprimerProspect(int id)
        {
            try
            {
                await _connector.Connection.OpenAsync();

                // Étape 1 : Récupérer les IDs des sources associées au prospect
                List<int> idSources = new List<int>();
                string requeteRecupererSources = "SELECT idSource FROM provenir WHERE idProspect = @idProspect";
                using (var command = await _connector.CreateCommandAsync(requeteRecupererSources, ("@idProspect", id)))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        idSources.Add(reader.GetInt32(0));
                    }
                }

                // Étape 2 : Supprimer les associations du prospect dans la table `Provenir`
                string requeteSupprimerAssociations = "DELETE FROM provenir WHERE idProspect = @idProspect";
                using (var command = await _connector.CreateCommandAsync(requeteSupprimerAssociations, ("@idProspect", id)))
                {
                    await command.ExecuteNonQueryAsync();
                }

                // Étape 3 : Supprimer le prospect de la table `Prospects`
                string requeteSupprimerProspect = "DELETE FROM prospects WHERE idProspect = @idProspect";
                using (var command = await _connector.CreateCommandAsync(requeteSupprimerProspect, ("@idProspect", id)))
                {
                    await command.ExecuteNonQueryAsync();
                }

                // Étape 4 : Vérifier et supprimer les sources orphelines
                string requeteVerifierAutresProspects = "SELECT COUNT(*) FROM provenir WHERE idSource = @idSource";
                string requeteSupprimerSource = "DELETE FROM sources WHERE idSource = @idSource";

                foreach (int idSource in idSources)
                {
                    using (var command = await _connector.CreateCommandAsync(requeteVerifierAutresProspects, ("@idSource", idSource)))
                    {
                        int count = Convert.ToInt32(await command.ExecuteScalarAsync());
                        if (count == 0)
                        {
                            using (var deleteCommand = await _connector.CreateCommandAsync(requeteSupprimerSource, ("@idSource", idSource)))
                            {
                                await deleteCommand.ExecuteNonQueryAsync();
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
                await _connector.Connection.CloseAsync();
            }
        }



        /// <summary>
        /// Retire un prospect de la liste noire en le réactivant dans la base de données.
        /// </summary>
        /// <param name="numTel">Le numéro de téléphone du prospect.</param>
        /// <returns>True si l'opération a réussi, False sinon.</returns>
        public async Task<ApiReponse> RetirerListeNoireProspect(string numTel)
        {
            ApiReponse apiReponse = new ApiReponse();
            try
            {
                await _connector.Connection.OpenAsync();

                // Hasher le numéro de téléphone avec SHA-256
                string hashTelephone = ServiceChiffrement.HashSHA256(sel2 + numTel);

                // Étape 1 : Vérifier si le prospect existe avec ce numéro hashé
                string requeteVerifierProspect = @"
                    SELECT idProspect, nom, prenom, dateImport, adresse, codePostal, mail 
                    FROM prospects 
                    WHERE telephone = @hashTelephone AND idStatus = 4"; // 4 = Liste noire

                int prospectId = -1;
                string nomChiffre = null, prenomChiffre = null, dateImportChiffre = null;
                string adresseChiffre = null, codePostalChiffre = null, mailChiffre = null;

                string nomClair;
                string prenomClair;

                using (var commandVerifier = await _connector.CreateCommandAsync(requeteVerifierProspect, ("@hashTelephone", hashTelephone)))
                using (var reader = await commandVerifier.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        prospectId = reader.GetInt32(reader.GetOrdinal("idProspect"));
                        nomChiffre = reader["nom"] as string;
                        prenomChiffre = reader["prenom"] as string;
                        dateImportChiffre = reader["dateImport"].ToString();
                        adresseChiffre = reader["adresse"] as string;
                        codePostalChiffre = reader["codePostal"] as string;
                        mailChiffre = reader["mail"] as string;
                    }
                }

                // Étape 2 : Si le prospect est trouvé, déchiffrer ses données et mettre à jour
                if (prospectId != -1)
                {
                    // Déchiffrer les données avec AES
                    string hashDonneesTel = sel1 + numTel;
                    nomClair = !string.IsNullOrEmpty(nomChiffre) ? ServiceChiffrement.Dechiffrer(nomChiffre, hashDonneesTel) : null;
                    prenomClair = !string.IsNullOrEmpty(prenomChiffre) ? ServiceChiffrement.Dechiffrer(prenomChiffre, hashDonneesTel) : null;
                    string dateImportClaire = ServiceChiffrement.Dechiffrer(dateImportChiffre, hashDonneesTel);
                    string adresseClaire = !string.IsNullOrEmpty(adresseChiffre) ? ServiceChiffrement.Dechiffrer(adresseChiffre, hashDonneesTel) : null;
                    string codePostalClair = !string.IsNullOrEmpty(codePostalChiffre) ? ServiceChiffrement.Dechiffrer(codePostalChiffre, hashDonneesTel) : null;
                    string mailClair = !string.IsNullOrEmpty(mailChiffre) ? ServiceChiffrement.Dechiffrer(mailChiffre, hashDonneesTel) : null;

                    // Mise à jour du prospect
                    string requeteUpdateProspect = @"
                        UPDATE prospects 
                        SET nom = @nomClair, 
                            prenom = @prenomClair, 
                            telephone = @numTel, 
                            dateImport = @dateImportClaire,
                            adresse = @adresseClaire,
                            codePostal = @codePostalClair,
                            mail = @mailClair,
                            idStatus = 0 
                        WHERE idProspect = @idProspect";

                    try
                    {
                        using (var commandUpdate = await _connector.CreateCommandAsync(requeteUpdateProspect,
                        ("@nomClair", nomClair ?? (object)DBNull.Value),
                        ("@prenomClair", prenomClair ?? (object)DBNull.Value),
                        ("@numTel", numTel),
                        ("@dateImportClaire", dateImportClaire),
                        ("@adresseClaire", adresseClaire ?? (object)DBNull.Value),
                        ("@codePostalClair", codePostalClair ?? (object)DBNull.Value),
                        ("@mailClair", mailClair ?? (object)DBNull.Value),
                        ("@idProspect", prospectId)))
                        {
                            await commandUpdate.ExecuteNonQueryAsync();
                            apiReponse.Success = 0;
                            apiReponse.Message = $"Le prospect {numTel} ({nomClair} {prenomClair}) a été retiré de la liste noire.";
                        }
                    }
                    catch (Exception ex)
                    {
                        apiReponse.Success = 1; // Erreur lors de la mise à jour du prospect dans la database
                        apiReponse.Message = $"Erreur lors de la mise à jour du prospect dans la base de données : {ex.Message}";
                        Console.WriteLine(ex.Message);
                    }
                }
                else
                {
                    apiReponse.Success = 3;
                    apiReponse.Message = "Le prospect n'a pas été trouvé dans la liste noire.";
                }
            }
            catch (Exception ex)
            {
                apiReponse.Success = 2;
                apiReponse.Message = $"Erreur lors de la tentative de retrait du prospect de la liste noire : {ex.Message}";
                Console.WriteLine($"Erreur lors de la tentative de retrait du prospect de la liste noire : {ex.Message}");
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }


            return apiReponse;
        }


        /// <summary>
        /// Méthode pour ajouter les sources à un prospect.
        /// </summary>
        /// <param name="prospect">Le prospect auquel les sources doivent être ajoutées.</param>
        /// <returns>True si l'ajout a réussi, sinon False.</returns>
        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {
            try
            {
                if (_connector.Connection.State == ConnectionState.Closed)
                    await _connector.Connection.OpenAsync();

                // Récupérer l'ID et le statut du prospect
                int idProspect = await RecupererIdProspect(prospect.telephone);
                int statusProspect = await RecupererStatutProspect(idProspect);

                const int maxSource = 3;

                // Si le prospect n'est pas dans la liste noire
                if (statusProspect != 4 && idProspect > 0)
                {
                    // Récupération des sources existantes pour ce prospect
                    var sourceDAO = new SourceDAO();
                    List<string> listSourceDeProspect = await sourceDAO.RecupererSourcesDeProspect(idProspect);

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
                            int idSource = await sourceDAO.InsererSourceSiInexistante(source);
                            if (idSource > 0)
                            {
                                using (var command = await _connector.CreateCommandAsync(insertProvenirQuery,
                                    ("@idProspect", idProspect),
                                    ("@idSource", idSource)))
                                {
                                    await command.ExecuteNonQueryAsync();
                                }
                            }
                        }

                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout des sources au prospect : {ex.Message}");
                return false;
            }
            finally
            {
                if (_connector.Connection.State == ConnectionState.Open)
                    await _connector.Connection.CloseAsync();
            }
        }

        /// <summary>
        /// Récupère un prospect à partir de son adresse email.
        /// </summary>
        /// <param name="email">Adresse email du prospect.</param>
        /// <returns>Le prospect correspondant ou null s'il n'est pas trouvé.</returns>
        public async Task<Prospect?> RecupererProspectParEmail(string email)
        {
            Prospect? prospect = null;

            string query = @"
        SELECT idProspect, nom, prenom, telephone, adresse, codePostal, mail, idStatus
        FROM Prospects
        WHERE mail = @mail";

            try
            {
                await _connector.Connection.OpenAsync();
                using (var command = await _connector.CreateCommandAsync(query, ("@mail", email)))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        prospect = new Prospect
                        {
                            idProspect = reader.GetInt32(reader.GetOrdinal("idProspect")),
                            nom = reader.GetString(reader.GetOrdinal("nom")),
                            prenom = reader.GetString(reader.GetOrdinal("prenom")),
                            telephone = reader.IsDBNull(reader.GetOrdinal("telephone")) ? null : reader.GetString(reader.GetOrdinal("telephone")),
                            adresse = reader.IsDBNull(reader.GetOrdinal("adresse")) ? null : reader.GetString(reader.GetOrdinal("adresse")),
                            codePostal = reader.IsDBNull(reader.GetOrdinal("codePostal")) ? null : reader.GetString(reader.GetOrdinal("codePostal")),
                            mail = reader.IsDBNull(reader.GetOrdinal("mail")) ? null : reader.GetString(reader.GetOrdinal("mail")),
                            statut = (Statut)reader.GetInt32(reader.GetOrdinal("idStatus"))
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération du prospect par email : {ex.Message}");
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return prospect;
        }

        private async Task<string> formatNumTel(string numTel)
        {
            string numTelSansEspace = numTel.Trim();
            numTelSansEspace = numTelSansEspace.Replace(" ", "");
            if (numTelSansEspace.StartsWith("+33"))
                numTelSansEspace = numTelSansEspace.Replace("+33", "0");

            bool isNumTelFormate = numTelSansEspace.Length == 10 && numTelSansEspace.All(char.IsDigit);
            if (isNumTelFormate)
            {
                return numTelSansEspace;
            }
            else
            {
                return ""; //Vide car le serveur gère ce cas
            }
        }
    }
}

