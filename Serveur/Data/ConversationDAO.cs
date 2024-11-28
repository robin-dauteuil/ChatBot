using Serveur.Data.ConnexionBDD;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Scenarios;

namespace Serveur.Data
{
    public class ConversationDAO : IConversationDAO
    {
        private IBDDConnector _connector = new BDDConnectorSQLite();
        public ConversationDAO()
        { }

        public async Task<Conversation?> RecupererConversationProspect(int idProspect)
        {
            Conversation? conversation = null;

            string query = @"
            SELECT 
                c.ConversationId AS ConversationId,
                c.idEtat AS EtatConversation,
                q.idQuestion AS QuestionId,
                q.intitule AS QuestionIntitule,
                ca.idCampagne AS CampagneId,
                ca.nom AS CampagneNom
            FROM 
                Conversations c
            JOIN 
                Questions q ON c.idQuestion = q.idQuestion
            JOIN 
                Campagnes ca ON c.idCampagne = ca.idCampagne
            WHERE 
                c.idProspect = @idProspect
            AND c.idEtat = @etatEnCours;";

            try
            {
                await _connector.Connection.OpenAsync();

                using (var command = await _connector.CreateCommandAsync(query,
                    ("@idProspect", idProspect),
                    ("@etatEnCours", (int)EtatConversation.EnCours)))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var question = new Question
                            {
                                id = reader.GetInt32(reader.GetOrdinal("QuestionId")),
                                message = reader.GetString(reader.GetOrdinal("QuestionIntitule"))
                            };

                            var campagne = new Campagne
                            {
                                id = reader.GetInt32(reader.GetOrdinal("CampagneId")),
                                nom = reader.GetString(reader.GetOrdinal("CampagneNom"))
                            };

                            conversation = new Conversation
                            {
                                id = reader.GetInt32(reader.GetOrdinal("ConversationId")),
                                etat = (EtatConversation)reader.GetInt32(reader.GetOrdinal("EtatConversation")),
                                questionActuelle = question
                                
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération de la conversation : {ex.Message}");
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return conversation;
        }

    }
}

