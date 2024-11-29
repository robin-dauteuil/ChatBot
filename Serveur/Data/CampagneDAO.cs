using Serveur.Data.ConnexionBDD;
using Serveur.Model.Campagnes;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;

namespace Serveur.Data
{
    public class CampagneDAO : ICampagneDAO
    {
        private IBDDConnector _connector = new BDDConnectorSQLite();

        public async Task<bool> CreerCampagneAvecConversations(ChatBotProj.ScenarioChatbot scenario, List<Prospect> prospects, string nomCampagne)
        {
            bool success = false;

            string queryInsertCampagne = @"
                INSERT INTO Campagnes (nom, dateCampagne, idScenario)
                VALUES (@nomCampagne, @dateCampagne, @idScenario);
        
                SELECT last_insert_rowid() AS idCampagne;
            ";

            string queryInsertConversation = @"
                INSERT INTO Conversations (idProspect, idCampagne, idQuestionActuelle)
                VALUES (@idProspect, @idCampagne, @idQuestionActuelle);
            ";

            try
            {
                await _connector.Connection.OpenAsync();
                using (var transaction = await _connector.Connection.BeginTransactionAsync())
                {
                    // Étape 1 : Insérer la campagne
                    int idCampagne;
                    using (var command = await _connector.CreateCommandAsync(queryInsertCampagne,
                        ("@nomCampagne", nomCampagne),
                        ("@dateCampagne", DateTime.Now),
                        ("@idScenario", scenario.id)))
                    {
                        idCampagne = Convert.ToInt32(await command.ExecuteScalarAsync());
                    }

                    // Étape 2 : Insérer les conversations pour chaque prospect
                    foreach (var prospect in prospects)
                    {
                        using (var command = await _connector.CreateCommandAsync(queryInsertConversation,
                            ("@idProspect", prospect.idProspect),
                            ("@idCampagne", idCampagne),
                            ("@idQuestionActuelle", scenario.questionInitiale.id)))
                        {
                            await command.ExecuteNonQueryAsync();
                        }
                    }

                    // Commit de la transaction
                    await transaction.CommitAsync();
                    success = true;
                }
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
