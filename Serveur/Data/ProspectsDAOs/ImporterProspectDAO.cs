using Serveur.Data.ConnexionBDD;
using Serveur.Model.Prospects;
using Serveur.Services;
using System.Data;
using System.Text;

namespace Serveur.Data.ProspectsDAOs
{

    /// <summary>
    /// Classe ImporterProspectDAO pour la gestion de l'importation de prospects dans la base de données.
    /// </summary>
    public class ImporterProspectDAO : IImpoterProspectDAO
    {

        private IBDDConnector _connector;
        private ISourceDAO sourceDAO;
        private string sel2;


        /// <summary>
        /// Constructeur de la classe ImporterProspectDAO.
        /// </summary>
        /// <param name="connector">IBDDConnector pour gérer la connexion à la bdd</param>
        /// <param name="sourceDAO">SourceDAO pour faire les opérations sur les surces des prospects</param>
        public ImporterProspectDAO(IBDDConnector connector, ISourceDAO sourceDAO)
        {
            _connector = connector;
            this.sourceDAO = sourceDAO;
            sel2 = "scelle2";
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
            List<string> blacklistedProspects = new List<string>(); // Liste des prospects en liste noire

            try
            {
                await _connector.Connection.OpenAsync();

                // Vérification des prospects et construction du message d'erreur
                foreach (var prospect in prospects)
                {
                    prospect.telephone = await TelephoneFormateur.FormatNumTel(prospect.telephone);

                    List<string> infoManquante = new List<string>();
                    if (string.IsNullOrWhiteSpace(prospect.nom))
                        infoManquante.Add("Nom");
                    if (string.IsNullOrWhiteSpace(prospect.prenom))
                        infoManquante.Add("Prénom");
                    if (string.IsNullOrWhiteSpace(prospect.telephone))
                        infoManquante.Add("Téléphone");

                    // Vérifier si le prospect est en liste noire
                    string hashTelephone = ServiceChiffrement.HashSHA256("scelle2" + prospect.telephone);
                    string queryListeNoire = @"
                    SELECT 1 
                    FROM prospects 
                    WHERE telephone = @hashTelephone AND idStatus = 4"; // 4 = Liste noire

                    using (var command = await _connector.CreateCommandAsync(queryListeNoire, ("@hashTelephone", hashTelephone)))
                    {
                        var resultListeNoire = await command.ExecuteScalarAsync();
                        if (resultListeNoire != null)
                        {
                            // Le prospect est en liste noire, l'ajouter à la liste et le retirer de la liste à importer
                            blacklistedProspects.Add(prospect.telephone);
                            prospectsAImporter.Remove(prospect);
                            prospectIgnoreCompteur++;
                            continue; // Passer au prospect suivant
                        }
                    }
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

                if (prospectIgnoreCompteur > 0)
                {
                    messageRetour.AppendLine($"\n{prospectIgnoreCompteur} prospect(s) ont été ignoré(s).");

                    if (blacklistedProspects.Count > 0)
                    {
                        messageRetour.AppendLine($"Parmi eux, {blacklistedProspects.Count} prospect(s) étaient déjà en liste noire :");
                        foreach (string prospect in blacklistedProspects)
                        {
                            messageRetour.AppendLine($"- {prospect}");
                        }
                    }
                }


                // Cas où aucun prospect n'est valide
                if (prospectsAImporter.Count == 0)
                {
                    if (apiReponse.Success != 1) // Aucun prospect ignoré, donc la liste initiale était vide
                    {
                        messageRetour.AppendLine(Ressources.StringsServeur.listeVide);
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


                        int idProspect = 0;
                        // Récupérer l'ID du prospect inséré
                        string getLastInsertedIdQuery = @"
                            SELECT idProspect 
                            FROM prospects 
                            WHERE telephone = @telephone
                            LIMIT 1;
                            ";

                        using (var getIdCommand = await _connector.CreateCommandAsync(
                            getLastInsertedIdQuery,
                            ("@telephone", prospect.telephone)))
                        {
                            var result = await getIdCommand.ExecuteScalarAsync();
                            if (result != null)
                            {
                                idProspect = Convert.ToInt32(result);
                            }
                        }

                        if (idProspect > 0)
                        {
                            // Ajouter les sources associées au prospect
                            prospect.idProspect = idProspect; // Met à jour l'ID du prospect dans l'objet
                            await sourceDAO.AjouterSourceProspect(prospect);
                        }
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
                    messageRetour.Insert(0,Ressources.StringsServeur.erreurCertainProspect+ "\n");
                }

                apiReponse.Message = messageRetour.ToString();
            }
            catch (Exception ex)
            {
                apiReponse.Success = 4; // Erreur générale lors de l'import
                apiReponse.Message = Ressources.StringsServeur.erreurImport+ex.Message;
               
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
    }
}
