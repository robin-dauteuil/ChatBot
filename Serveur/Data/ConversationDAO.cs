using Serveur.Data.ConnexionBDD;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Scenarios;
using System.Threading.Tasks;
using System;
using Serveur.Model.Prospects;
using System.Collections.Generic;

namespace Serveur.Data
{
    /// <summary>
    /// DAO pour la gestion des conversations avec les prospects.
    /// </summary>
    public class ConversationDAO : IConversationDAO
    {
        private IBDDConnector _connector;

        /// <summary>
        /// Constructeur par défaut, initialise le connecteur BDD par injection de dépendance.
        /// </summary>
        /// <param name="bddconnector">connecteur à la bdd pour initialiser des DbCommand</param>
        public ConversationDAO(IBDDConnector bddconnector)
        {
            _connector = bddconnector;
        }

        /// <summary>
        /// Récupère la conversation en cours d'un prospect donné.
        /// </summary>
        /// <param name="idProspect">Identifiant du prospect.</param>
        /// <returns>La conversation en cours, ou null si aucune conversation n'est trouvée.</return
        public async Task<ApiReponse<Conversation>> RecupererConversationProspectEnCours(int idProspect)
        {
            Conversation? conversation = null;
            ApiReponse<Conversation> apiReponse = new ApiReponse<Conversation>() { Success = 1 };


            // Requête pour récupérer les détails de la conversation en cours
            string queryConversation = @"
                SELECT 
                    c.idConversation AS ConversationId,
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

            // Requête pour récupérer les transitions d'une question donnée
            string queryTransitions = @"
                SELECT 
                    t.reponse AS ReponseMessage,
                    t.etatReponse AS EtatReponse,
                    t.idSuivant AS QuestionSuivanteId,
                    q.intitule AS QuestionSuivanteIntitule
                FROM 
                    Suivre t
                LEFT JOIN 
                    Questions q ON t.idSuivant = q.idQuestion
                WHERE 
                    t.idQuestion = @idQuestionActuelle;";

            try
            {
                if(_connector.Connection.State != System.Data.ConnectionState.Open)
                    await _connector.Connection.OpenAsync();

                // Étape 1 : Récupérer les détails de la conversation
                using (var commandConversation = await _connector.CreateCommandAsync(queryConversation,
                    ("@idProspect", idProspect),
                    ("@etatEnCours", (int)EtatConversation.EnCours)))
                {
                    using (var reader = await commandConversation.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            // Construire la question actuelle
                            var question = new Question
                            {
                                id = reader.GetInt32(reader.GetOrdinal("QuestionId")),
                                message = reader.GetString(reader.GetOrdinal("QuestionIntitule")),
                                transitions = new Dictionary<Reponse, Question>() // Initialiser les transitions
                            };

                            // Construire les détails de la campagne
                            var campagne = new Campagne
                            {
                                id = reader.GetInt32(reader.GetOrdinal("CampagneId")),
                                nom = reader.GetString(reader.GetOrdinal("CampagneNom"))
                            };

                            // Construire l'objet Conversation
                            conversation = new Conversation
                            {
                                id = reader.GetInt32(reader.GetOrdinal("ConversationId")),
                                etat = (EtatConversation)reader.GetInt32(reader.GetOrdinal("EtatConversation")),
                                questionActuelle = question,
                                campagne = campagne
                            };

                            List<Message> messages = new List<Message>();
                            if (conversation.id != null)
                            {
                                messages = await RecupererMessagesParIdConversation(conversation.id);
                                conversation.messages = messages;
                            }
                            

                            // Étape 2 : Charger les transitions pour la question actuelle (et récursivement pour leurs questions suivantes)
                            await ChargerTransitionsRecursives(question, queryTransitions);

                            apiReponse.Success = 0;
                            apiReponse.Message = Ressources.StringsServeur.confConv;
                            apiReponse.Data = conversation;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                apiReponse.Success = 2;
                apiReponse.Message = Ressources.StringsServeur.erreurConv;
            }
            if (apiReponse.Success != 0)
            {
                apiReponse.Success = 1;
                apiReponse.Message = Ressources.StringsServeur.aucuneConversation;
            }
            
            // Retourner la conversation ou null si aucune conversation n'a été trouvée
            return apiReponse;
        }

        /// <summary>
        /// Charge récursivement les transitions d'une question et leurs questions suivantes.
        /// </summary>
        /// <param name="question">La question actuelle.</param>
        /// <param name="queryTransitions">Requête SQL pour récupérer les transitions.</param>
        private async Task ChargerTransitionsRecursives(Question question, string queryTransitions)
        {
            // Charger les transitions pour une question donnée
            using (var commandTransitions = await _connector.CreateCommandAsync(queryTransitions,
                ("@idQuestionActuelle", question.id)))
            using (var readerTransitions = await commandTransitions.ExecuteReaderAsync())
            {
                while (await readerTransitions.ReadAsync())
                {
                    // Créer l'objet Reponse
                    var reponse = new Reponse
                    {
                        message = readerTransitions.GetString(readerTransitions.GetOrdinal("ReponseMessage")),
                        etat = (EtatReponse)readerTransitions.GetInt32(readerTransitions.GetOrdinal("EtatReponse"))
                    };

                    // Créer la question suivante si elle existe
                    Question? questionSuivante = null;
                    if (!readerTransitions.IsDBNull(readerTransitions.GetOrdinal("QuestionSuivanteId")))
                    {
                        questionSuivante = new Question
                        {
                            id = readerTransitions.GetInt32(readerTransitions.GetOrdinal("QuestionSuivanteId")),
                            message = readerTransitions.GetString(readerTransitions.GetOrdinal("QuestionSuivanteIntitule")),
                            transitions = new Dictionary<Reponse, Question>()
                        };

                        // Charger les transitions de la question suivante récursivement
                        await ChargerTransitionsRecursives(questionSuivante, queryTransitions);
                    }

                    // Ajouter la transition à la question actuelle
                    question.AjouterTransition(reponse, questionSuivante);
                }
            }
        }

        public async Task<bool> MettreAJourQuestionActuelle(Conversation conversation, Question question)
        {
            string query = @"
                UPDATE Conversations
                SET idQuestion = @idQuestion
                WHERE idConversation = @idConversation;";

            bool result = false;

            try
            {
                await _connector.Connection.OpenAsync();

                using (var command = await _connector.CreateCommandAsync(query,
                    ("@idQuestion", question.id),
                    ("@idConversation", conversation.id)))
                {
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    result = rowsAffected > 0; // Vérifie si une ligne a été mise à jour
                }

                result = true;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return result;
        }

        public async Task<bool> InsererMessageProspect(string contenuMessage, Conversation conversation)
        {
            return await InsererMessage(contenuMessage, conversation, true);
        }

        public async Task<bool> InsererMessageChatBot(string contenuMessage, Conversation conversation)
        {
            return await InsererMessage(contenuMessage, conversation, false);
        }

        /// <summary>
        /// Méthode générique pour insérer un message dans la table Messages.
        /// </summary>
        /// <param name="contenuMessage">Le contenu du message.</param>
        /// <param name="conversation">La conversation associée au message.</param>
        /// <param name="estProspect">Indique si le message provient d'un prospect.</param>
        /// <returns>True si l'insertion est réussie, false sinon.</returns>
        private async Task<bool> InsererMessage(string contenuMessage, Conversation conversation, bool estProspect)
        {
            bool succes = false;

            if (string.IsNullOrWhiteSpace(contenuMessage))
                throw new ArgumentException("Le contenu du message ne peut pas être vide ou null.");

            string query = @"
                INSERT INTO Messages (message, dateMessage, estProspect, estImage, idConversation)
                VALUES (@message, @dateMessage, @estProspect, @estImage, @idConversation);";

            try
            {
                await _connector.Connection.OpenAsync();

                using (var command = await _connector.CreateCommandAsync(
                    query,
                    ("@message", contenuMessage),
                    ("@dateMessage", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                    ("@estProspect", estProspect),
                    ("@estImage", false), // Par défaut, pas une image
                    ("@idConversation", conversation.id)))
                {
                    await command.ExecuteNonQueryAsync();
                    succes = true;
                }
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return succes;
        }

        

        /// <summary>
        /// Termine une conversation en cours .
        /// </summary>
        /// <param name="idProspect">L'identifiant du prospect.</param>
        /// <returns>True si l'opération réussit, sinon False.</returns>
        public async Task<bool> TerminerConversation(int idProspect)
        {
            string queryTerminerConversation = @"
                UPDATE Conversations
                SET idEtat = @etatTerminee, idQuestion = NULL
                WHERE idProspect = @idProspect AND idEtat = @etatEnCours";

           

            bool success = false;

            try
            {
                await _connector.Connection.OpenAsync();

                using (var transaction = await _connector.Connection.BeginTransactionAsync())
                {
                    // Mettre à jour l'état de la conversation
                    using (var command = await _connector.CreateCommandAsync(queryTerminerConversation,
                        ("@etatTerminee", (int)EtatConversation.Terminee),
                        ("@idProspect", idProspect),
                        ("@etatEnCours", (int)EtatConversation.EnCours)))
                    {
                        await command.ExecuteNonQueryAsync();
                       
                    }

                   

                    // Commit transaction
                    await transaction.CommitAsync();
                    success = true;
                }
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return success;
        }

        public async Task<bool> VerifierSiReponseAttendue(Conversation conversation)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM Suivre
                WHERE idQuestion = @idQuestion";

            int count = -1;
            try
            {
                await _connector.Connection.OpenAsync();
                using (var command = await _connector.CreateCommandAsync(query,
                    ("@idQuestion", conversation.questionActuelle.id)))
                {
                    var result = await command.ExecuteScalarAsync();
                    count = Convert.ToInt32(result);

                    // Si le compte est supérieur à zéro, des transitions existent, donc une réponse est attendue
                    
                }
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return count > 0;
        }

        private async Task<List<Message>> RecupererMessagesParIdConversation(int idConversation)
        {
            List<Message> messages = new List<Message>();

       

            string query = @"
                SELECT idMessage, message, dateMessage, estProspect, estImage, idConversation 
                FROM messages
                WHERE idConversation = @idConversation";

            // Création de la commande SQL
            using (var command = await _connector.CreateCommandAsync(query, ("@idConversation", idConversation)))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    Message message = new Message
                    {
                        id = reader.GetInt32(0),
                        contenu = reader.GetString(1),
                        date = reader.GetDateTime(2),
                        envoyeParProspect = reader.GetBoolean(3),
                        estImage = reader.IsDBNull(4) ? false : reader.GetBoolean(4)
                    };
                    messages.Add(message);
                }
            }
          
            return messages;
        }

        public async Task<ApiReponse<List<Conversation>>> RecupererToutesConversationsProspect(int idProspect)
        {
            List<Conversation> conversations = new List<Conversation>();
            ApiReponse<List<Conversation>> apiReponse = new ApiReponse<List<Conversation>>() { Success = 1 };

            // Requête pour récupérer les détails des conversations
            string queryConversation = @"
            SELECT 
                c.idConversation AS ConversationId,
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
                c.idProspect = @idProspect;";

            // Requête pour récupérer les transitions d'une question donnée
            string queryTransitions = @"
            SELECT 
                t.reponse AS Reponse,
                t.idSuivant AS QuestionSuivanteId,
                q.intitule AS QuestionSuivanteIntitule
            FROM 
                Suivre t
            LEFT JOIN 
                Questions q ON t.idSuivant = q.idQuestion
            WHERE 
            t.idQuestion = @idQuestionActuelle;";

            try
            {
                if (_connector.Connection.State != System.Data.ConnectionState.Open)
                    await _connector.Connection.OpenAsync();

                // Étape 1 : Récupérer les détails de la conversation
                using (var commandConversation = await _connector.CreateCommandAsync(queryConversation,
                    ("@idProspect", idProspect),
                    ("@etatEnCours", (int)EtatConversation.EnCours)))
                {
                    using (var reader = await commandConversation.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // Construire la question actuelle
                            var question = new Question
                            {
                                id = reader.GetInt32(reader.GetOrdinal("QuestionId")),
                                message = reader.GetString(reader.GetOrdinal("QuestionIntitule")),
                                transitions = new Dictionary<Reponse, Question>() // Initialiser les transitions
                            };

                            // Construire les détails de la campagne
                            var campagne = new Campagne
                            {
                                id = reader.GetInt32(reader.GetOrdinal("CampagneId")),
                                nom = reader.GetString(reader.GetOrdinal("CampagneNom"))
                            };

                            // Construire l'objet Conversation
                            Conversation conversation = new Conversation
                            {
                                id = reader.GetInt32(reader.GetOrdinal("ConversationId")),
                                etat = (EtatConversation)reader.GetInt32(reader.GetOrdinal("EtatConversation")),
                                questionActuelle = question,
                                campagne = campagne
                            };

                            List<Message> messages = new List<Message>();
                            if (conversation.id != null)
                            {
                                messages = await RecupererMessagesParIdConversation(conversation.id);
                                conversation.messages = messages;
                            }


                            // Étape 2 : Charger les transitions pour la question actuelle (et récursivement pour leurs questions suivantes)
                            //await ChargerTransitionsRecursives(question, queryTransitions);

                            
                            conversations.Add(conversation);
                        }
                    }
                }
                apiReponse.Success = 0;
                apiReponse.Message = "Conversations récupérées avec succès";
                apiReponse.Data = conversations;
            }
            finally 
            {
                if (_connector.Connection.State != System.Data.ConnectionState.Closed)
                    await _connector.Connection.CloseAsync();
            }
            if (apiReponse.Success != 0)
            {
                apiReponse.Success = 1;
                apiReponse.Message = "Aucune conversation en cours trouvée pour ce prospect.";
            }

            // Retourner la conversation ou null si aucune conversation n'a été trouvée
            return apiReponse;
        }
    }
}


