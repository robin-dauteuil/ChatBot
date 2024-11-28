using Serveur.Data;
using Serveur.Data.ConnexionBDD;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;

namespace Serveur.ChatBotProj.Data
{
    public class CampagneDAO
    {
        private IBDDConnector _connector = new BDDConnectorSQLite();

        public async Task<bool> CreerCampagneAvecConversations(Scenario scenario, Prospect prospect, string nomCampagne)
        {
            bool success = false;

            string queryInsertCampagne = @"
                INSERT INTO Campagnes (nom, dateCampagne, idScenario)
                VALUES (@nomCampagne, @dateCampagne, @idScenario);
        
                SELECT last_insert_rowid() AS idCampagne;
            ";

            string queryInsertConversation = @"
                INSERT INTO Conversations (idProspect, idCampagne, idQuestion, idEtat)
                VALUES (@idProspect, @idCampagne, @idQuestionActuelle, @idEtat);";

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

                    
                var commandConversation = await _connector.CreateCommandAsync(queryInsertConversation,
                ("@idProspect", prospect.idProspect),
                ("@idCampagne", idCampagne),
                ("@idQuestionActuelle", scenario.questionInitiale.id),
                ("@idEtat", (int)EtatConversation.EnCours)); // Initialise l'état à "EnCours"
                        
                await commandConversation.ExecuteNonQueryAsync();

                
                var commandUpdateStatus = await _connector.CreateCommandAsync(queryUpdateProspectStatus,
                    ("@idStatus", (int)Statut.EN_COURS),
                ("@idProspect", prospect.idProspect));
                        
                await commandUpdateStatus.ExecuteNonQueryAsync();
                    

                    

                    
                    success = true;
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la création de la campagne : {ex.Message}");
                success = false;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return success;
        }

    }
}
