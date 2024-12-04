using Serveur.Data.ConnexionBDD;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Scenarios;
using System.Threading.Tasks;
using System;
using Serveur.Model.Prospects;

namespace Serveur.Data
{
    public class ConversationDAO : IConversationDAO
    {
        private IBDDConnector _connector = new BDDConnectorSQLite();
        public ConversationDAO()
        { }

        public async Task<Conversation?> RecupererConversationProspectEnCours(int idProspect)
        {
            Conversation? conversation = null;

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
                t.reponse AS Reponse,
                t.idSuivant AS QuestionSuivanteId,
                q.intitule AS QuestionSuivanteIntitule
            FROM 
                Suivre t
            JOIN 
                Questions q ON t.idSuivant = q.idQuestion
            WHERE 
            t.idQuestion = @idQuestionActuelle;";

            try
            {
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
                                transitions = new Dictionary<string, Question>() // Initialiser les transitions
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

                            // Étape 2 : Charger les transitions pour la question actuelle (et récursivement pour leurs questions suivantes)
                            await ChargerTransitionsRecursives(question, queryTransitions);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Gérer les exceptions et afficher un message d'erreur
                Console.WriteLine($"Erreur lors de la récupération de la conversation : {ex.Message}");
            }
            finally
            {
                // Fermer la connexion à la base de données
                //await _connector.Connection.CloseAsync();
            }

            // Retourner la conversation ou null si aucune conversation n'a été trouvée
            return conversation;
        }


        public async Task<bool> TerminerConversationEtRefuserProspect(int idConversation, int idProspect)
        {
            bool success = false;

            string queryTerminerConversation = @"
                UPDATE Conversations
                SET idEtat = @idEtatTerminee
                WHERE idConversation = @idConversation";

                    string queryMettreAJourStatutProspect = @"
                UPDATE Prospects
                SET idStatus = @idStatusRefuse
                WHERE idProspect = @idProspect";

            try
            {
                await _connector.Connection.OpenAsync();

                // Marquer la conversation comme terminée
                using (var commandTerminerConversation = await _connector.CreateCommandAsync(queryTerminerConversation,
                    ("@idEtatTerminee", (int)EtatConversation.Terminee),
                    ("@idConversation", idConversation)))
                {
                    await commandTerminerConversation.ExecuteNonQueryAsync();
                }

                // Mettre à jour le statut du prospect
                using (var commandMettreAJourStatut = await _connector.CreateCommandAsync(queryMettreAJourStatutProspect,
                    ("@idStatusRefuse", (int)Statut.REFUSE),
                    ("@idProspect", idProspect)))
                {
                    await commandMettreAJourStatut.ExecuteNonQueryAsync();
                }

                success = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour de la conversation et du statut du prospect : {ex.Message}");
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return success;
        }



        public async Task<Conversation?> RecupererConversationParEmail(string email)
        {
            Conversation? conversation = null;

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
                Prospects p ON c.idProspect = p.idProspect
            JOIN 
                Questions q ON c.idQuestion = q.idQuestion
            JOIN 
                Campagnes ca ON c.idCampagne = ca.idCampagne
            WHERE 
                p.mail = @Email
            AND c.idEtat = @EtatEnCours;";

                string queryTransitions = @"
            SELECT 
                t.reponse AS Reponse,
                t.idSuivant AS QuestionSuivanteId,
                qs.intitule AS QuestionSuivanteIntitule
            FROM 
                Suivre t
            JOIN 
                Questions qs ON t.idSuivant = qs.idQuestion
            WHERE 
                t.idQuestion = @idQuestionActuelle;";

            try
            {
                await _connector.Connection.OpenAsync();

                using (var commandConversation = await _connector.CreateCommandAsync(queryConversation,
                    ("@Email", email),
                    ("@EtatEnCours", (int)EtatConversation.EnCours)))
                {
                    using (var reader = await commandConversation.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var question = new Question
                            {
                                id = reader.GetInt32(reader.GetOrdinal("QuestionId")),
                                message = reader.GetString(reader.GetOrdinal("QuestionIntitule")),
                                transitions = new Dictionary<string, Question>() // Initialiser les transitions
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
                                questionActuelle = question,
                                campagne = campagne
                            };

                            // Récupérer les transitions pour la question actuelle
                            using (var commandTransitions = await _connector.CreateCommandAsync(queryTransitions,
                                ("@idQuestionActuelle", question.id)))
                            {
                                using (var readerTransitions = await commandTransitions.ExecuteReaderAsync())
                                {
                                    while (await readerTransitions.ReadAsync())
                                    {
                                        string reponse = readerTransitions.GetString(readerTransitions.GetOrdinal("Reponse"));
                                        var questionSuivante = new Question
                                        {
                                            id = readerTransitions.GetInt32(readerTransitions.GetOrdinal("QuestionSuivanteId")),
                                            message = readerTransitions.GetString(readerTransitions.GetOrdinal("QuestionSuivanteIntitule"))
                                        };

                                        //question.transitions[reponse] = questionSuivante;
                                        question.AjouterTransition(reponse, questionSuivante);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération de la conversation par email : {ex.Message}");
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return conversation;
        }



        private async Task ChargerTransitionsRecursives(Question question, string queryTransitions)
        {
            // Charger les transitions pour une question donnée
            var commandTransitions = await _connector.CreateCommandAsync(queryTransitions,
                ("@idQuestionActuelle", question.id));

            using (var readerTransitions = await commandTransitions.ExecuteReaderAsync())
            {
                while (await readerTransitions.ReadAsync())
                {
                    string reponse = readerTransitions.GetString(readerTransitions.GetOrdinal("Reponse"));
                    var questionSuivante = new Question
                    {
                        id = readerTransitions.GetInt32(readerTransitions.GetOrdinal("QuestionSuivanteId")),
                        message = readerTransitions.GetString(readerTransitions.GetOrdinal("QuestionSuivanteIntitule")),
                        transitions = new Dictionary<string, Question>() // Initialiser les transitions pour les suivantes
                    };

                    // Ajouter la transition à la question actuelle
                    //question.transitions[reponse] = questionSuivante;
                    question.AjouterTransition(reponse, questionSuivante);

                    // Récursivement charger les transitions pour la question suivante
                    await ChargerTransitionsRecursives(questionSuivante, queryTransitions);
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
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour de la question actuelle : {ex.Message}");
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return result;
        }

        /// <summary>
        /// Insère un message envoyé par un prospect dans la table Messages.
        /// </summary>
        /// <param name="contenuMessage">Le contenu du message.</param>
        /// <param name="conversation">La conversation associée au message.</param>
        /// <returns>True si l'insertion est réussie, false sinon.</returns>
        public async Task<bool> InsererMessageProspect(string contenuMessage, Conversation conversation)
        {
            return await InsererMessage(contenuMessage, conversation, true);
        }


        /// <summary>
        /// Insère un message envoyé par une autre source (chatbot, conseiller, etc.) dans la table Messages.
        /// </summary>
        /// <param name="contenuMessage">Le contenu du message.</param>
        /// <param name="conversation">La conversation associée au message.</param>
        /// <returns>True si l'insertion est réussie, false sinon.</returns>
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
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'insertion du message : {ex.Message}");
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return succes;
        }


        public async Task<bool> VerifierAucuneConversationEnCours(int idProspect)
        {
            string query = @"
                SELECT COUNT(*)
                FROM Conversations
                WHERE idProspect = @idProspect AND idEtat = @etatEnCours";

            try
            {
                await _connector.Connection.OpenAsync();

                using (var command = await _connector.CreateCommandAsync(query,
                    ("@idProspect", idProspect),
                    ("@etatEnCours", (int)EtatConversation.EnCours)))
                {
                    int count = Convert.ToInt32(await command.ExecuteScalarAsync());
                    return count == 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la vérification des conversations en cours : {ex.Message}");
                return false;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }
        }


        public async Task<bool> TerminerConversationEtMettreAJourStatut(int idProspect, Statut nouveauStatut)
        {
            string queryTerminerConversation = @"
                UPDATE Conversations
                SET idEtat = @etatTerminee
                WHERE idProspect = @idProspect AND idEtat = @etatEnCours";

            string queryMettreAJourStatut = @"
                UPDATE Prospects
                SET idStatus = @nouveauStatut
                WHERE idProspect = @idProspect";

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
                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        if (rowsAffected == 0)
                        {
                            throw new InvalidOperationException("Aucune conversation en cours trouvée pour ce prospect.");
                        }
                    }

                    // Mettre à jour le statut du prospect
                    using (var command = await _connector.CreateCommandAsync(queryMettreAJourStatut,
                        ("@nouveauStatut", (int)nouveauStatut),
                        ("@idProspect", idProspect)))
                    {
                        await command.ExecuteNonQueryAsync();
                    }

                    // Commit transaction
                    await transaction.CommitAsync();
                    success = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour : {ex.Message}");
                success = false;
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
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la vérification des transitions pour la question {conversation.questionActuelle.id} : {ex.Message}");
                throw;
            }

            return count > 0;
        }









    }
}

