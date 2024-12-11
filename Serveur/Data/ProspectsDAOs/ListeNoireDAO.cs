using Serveur.Data.ConnexionBDD;
using Serveur.Model.Prospects;
using Serveur.Services;

namespace Serveur.Data.ProspectsDAOs
{
    /// <summary>
    /// DAO pour la gestion de la liste noire des prospects.
    /// </summary>
    public class ListeNoireDAO : IListeNoireDAO
    {

        private IBDDConnector _connector;
        private string sel1 = "sel1";
        private string sel2 = "scelle2";

        /// <summary>
        /// Constructeur de la classe ListeNoireDAO
        /// </summary>
        /// <param name="connector">connecteur à la bdd pour initialiser des DbCommand</param>
        public ListeNoireDAO(IBDDConnector connector)
        {
            _connector = connector;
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

    }
}
