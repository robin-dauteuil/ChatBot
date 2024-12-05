using Microsoft.Data.Sqlite;
using Serveur.Data;
using Serveur.Data.ConnexionBDD;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;

namespace Serveur.ChatBotProj.Data
{
    /// <summary>
    /// Classe DAO (Data Access Object) pour gérer les opérations liées aux campagnes dans la base de données.
    /// </summary>
    public class CampagneDAO : ICampagneDAO
    {
        // Instance du connecteur à la base de données
        private IBDDConnector _connector = new BDDConnectorSQLite();

        /// <summary>
        /// Crée une campagne et initialise une conversation associée pour un prospect donné.
        /// </summary>
        /// <param name="scenario">Le scénario associé à la campagne.</param>
        /// <param name="prospect">Le prospect cible de la campagne.</param>
        /// <param name="nomCampagne">Le nom de la campagne.</param>
        /// <returns>Un booléen indiquant si l'opération a réussi.</returns>
        public async Task<bool> CreerCampagneAvecConversations(Scenario scenario, Prospect prospect, string nomCampagne)
        {
            bool success = false;

            // Requête pour insérer une nouvelle campagne
            string queryInsertCampagne = @"
                INSERT INTO Campagnes (nom, dateCampagne, idScenario)
                VALUES (@nomCampagne, @dateCampagne, @idScenario);
        
                SELECT last_insert_rowid() AS idCampagne;
            ";

            // Requête pour insérer une nouvelle conversation associée au prospect
            string queryInsertConversation = @"
                INSERT INTO Conversations (idProspect, idCampagne, idQuestion, idEtat)
                VALUES (@idProspect, @idCampagne, @idQuestionActuelle, @idEtat);";

            // Requête pour mettre à jour le statut du prospect
            string queryUpdateProspectStatus = @"
                UPDATE Prospects
                SET idStatus = @idStatus
                WHERE idProspect = @idProspect;";

            try
            {
                await _connector.Connection.OpenAsync();

                // Étape 1 : Insérer la campagne
                int idCampagne;
                using (var command = await _connector.CreateCommandAsync(queryInsertCampagne,
                    ("@nomCampagne", nomCampagne),
                    ("@dateCampagne", DateTime.Now),
                    ("@idScenario", scenario.id)))
                {
                    idCampagne = Convert.ToInt32(await command.ExecuteScalarAsync());
                }

                // Étape 2 : Insérer la conversation associée au prospect
                var commandConversation = await _connector.CreateCommandAsync(queryInsertConversation,
                    ("@idProspect", prospect.idProspect),
                    ("@idCampagne", idCampagne),
                    ("@idQuestionActuelle", scenario.questionInitiale.id),
                    ("@idEtat", (int)EtatConversation.EnCours)); // État initial à "EnCours"
                await commandConversation.ExecuteNonQueryAsync();

                // Étape 3 : Mettre à jour le statut du prospect
                var commandUpdateStatus = await _connector.CreateCommandAsync(queryUpdateProspectStatus,
                    ("@idStatus", (int)Statut.EN_COURS),
                    ("@idProspect", prospect.idProspect));
                await commandUpdateStatus.ExecuteNonQueryAsync();

                success = true; // L'opération a réussi
            }
            catch (Exception ex)
            {
                // Gérer les erreurs et les afficher dans la console
                Console.WriteLine($"Erreur lors de la création de la campagne : {ex.Message}");
                success = false;
            }
            finally
            {
                // S'assurer que la connexion est fermée
                await _connector.Connection.CloseAsync();
            }

            return success; // Retourner le résultat de l'opération
        }



        /// <summary>
        /// Récupère le nom de la campagne associée à une conversation.
        /// </summary>
        /// <param name="idConversation">ID de la conversation.</param>
        /// <returns>Le nom de la campagne ou null si aucun résultat n'est trouvé.</returns>
        public async Task<string?> RecupererNomCampagneDepuisConversation(int idConversation)
        {
            string query = @"
                SELECT c.nom 
                FROM Campagnes c
                JOIN Conversations conv ON c.idCampagne = conv.idCampagne
                WHERE conv.idConversation = @idConversation";

            try
            {
                await _connector.Connection.OpenAsync();
                using (var command = await _connector.CreateCommandAsync(query,
                    ("@idConversation", idConversation)))
                {
                    var result = await command.ExecuteScalarAsync();
                    return result?.ToString(); // Retourne le nom de la campagne ou null si non trouvé
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération du nom de la campagne : {ex.Message}");
                throw;
            }
        }


    }
}
