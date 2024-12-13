using Microsoft.Data.Sqlite;
using Serveur.Data.ConnexionBDD;
using Serveur.Model.Scenarios;

namespace Serveur.Data
{
    /// <summary>
    /// Classe responsable des interactions avec la base de données pour la gestion des scénarios.
    /// Permet de récupérer, enregistrer et associer des scénarios à des campagnes ou des prospects.
    /// </summary>
    public class ScenarioDAO : IScenarioDAO
    {
        private IBDDConnector _connector;

        /// <summary>
        /// Constructeur de la classe ScenarioDAO.
        /// </summary>
        /// <param name="connector"></param>
        public ScenarioDAO(IBDDConnector connector)
        {
            _connector = connector;
        }

        /// <summary>
        /// Récupère tous les scénarios avec leurs questions et transitions.
        /// </summary>
        /// <returns>Liste de scénarios.</returns>
        public async Task<List<Scenario>> RecupererTousScenarios()
        {
            var scenarios = new List<Scenario>();
            var questionsDictionary = new Dictionary<int, Question>();

            try
            {
                await _connector.Connection.OpenAsync();

                // Étape 1 : Charger tous les scénarios avec leurs questions initiales
                string queryScenarios = @"
                SELECT s.idScenario, s.nom, s.idQuestionInitiale, s.dateModification, q.intitule AS intituleInitiale, q.profondeur
                FROM Scenarios_Chatbot s
                LEFT JOIN Questions q ON s.idQuestionInitiale = q.idQuestion";

                using (var command = await _connector.CreateCommandAsync(queryScenarios))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idScenario = reader.GetInt32(reader.GetOrdinal("idScenario"));
                        string nom = reader.GetString(reader.GetOrdinal("nom"));

                        DateTime? dateModification = null;
                        if (!reader.IsDBNull(reader.GetOrdinal("dateModification")))
                        {
                            dateModification = reader.GetDateTime(reader.GetOrdinal("dateModification"));
                        }

                        // Créer un nouveau scénario
                        var scenario = new Scenario { id = idScenario, nom = nom, dateModification = dateModification };
                        scenarios.Add(scenario);

                        // Gérer la question initiale
                        if (!reader.IsDBNull(reader.GetOrdinal("idQuestionInitiale")) &&
                            !reader.IsDBNull(reader.GetOrdinal("intituleInitiale")) && 
                                !reader.IsDBNull(reader.GetOrdinal("profondeur")))
                        {
                            int idQuestionInitiale = reader.GetInt32(reader.GetOrdinal("idQuestionInitiale"));
                            string intituleInitiale = reader.GetString(reader.GetOrdinal("intituleInitiale"));
                            int profondeur = reader.GetInt32(reader.GetOrdinal("profondeur"));

                            var initialQuestion = new Question { id = idQuestionInitiale, message = intituleInitiale, profondeur = profondeur };
                            questionsDictionary[idQuestionInitiale] = initialQuestion;

                            scenario.questionInitiale = initialQuestion;
                        }
                    }
                }

                // Étape 2 : Charger toutes les questions
                string queryQuestions = @"
                SELECT q.idQuestion, q.intitule, q.idScenario, q.profondeur
                FROM Questions q";

                using (var command = await _connector.CreateCommandAsync(queryQuestions))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idQuestion = reader.GetInt32(reader.GetOrdinal("idQuestion"));
                        string intitule = reader.GetString(reader.GetOrdinal("intitule"));
                        int idScenario = reader.GetInt32(reader.GetOrdinal("idScenario"));
                        int profondeur = reader.GetInt32(reader.GetOrdinal("profondeur"));

                        // Éviter d'écraser les questions initiales déjà chargées
                        if (!questionsDictionary.ContainsKey(idQuestion))
                        {
                            questionsDictionary[idQuestion] = new Question { id = idQuestion, message = intitule, profondeur = profondeur };
                        }
                    }
                }

                // Étape 3 : Charger toutes les transitions
                string queryTransitions = @"
                        SELECT s.idQuestion, s.reponse, s.idSuivant, s.etatReponse
                        FROM Suivre s";

                using (var command = await _connector.CreateCommandAsync(queryTransitions))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idQuestion = reader.GetInt32(reader.GetOrdinal("idQuestion"));

                        var reponse = new Reponse
                        {
                            message = reader.GetString(reader.GetOrdinal("reponse")),
                            etat = (EtatReponse)reader.GetInt32(reader.GetOrdinal("etatReponse"))
                        };

                        // Vérifier si idSuivant est null
                        int? idSuivant = reader.IsDBNull(reader.GetOrdinal("idSuivant"))
                            ? (int?)null
                            : reader.GetInt32(reader.GetOrdinal("idSuivant"));

                        // Ajouter la transition si la question d'origine existe
                        if (questionsDictionary.ContainsKey(idQuestion))
                        {
                            var questionSuivante = idSuivant.HasValue && questionsDictionary.ContainsKey(idSuivant.Value)
                                ? questionsDictionary[idSuivant.Value]
                                : null;

                            questionsDictionary[idQuestion].AjouterTransition(reponse, questionSuivante);
                        }
                    }
                }

            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return scenarios;
        }

        /// <summary>
        /// Enregistre un scénario dans la base de données
        /// </summary>
        /// <param name="scenario"></param>
        /// <returns></returns>
        public async Task<ApiReponse> EnregistrerScenario(Scenario scenario)
        {
            ApiReponse apiReponse = new ApiReponse();

            try
            {
                if (scenario.id != 0)
                {
                    ApiReponse reponse = await SupprimerScenario(scenario.id);

                    if (reponse.Success != 0)
                    {
                        apiReponse.Success = 1; // Erreur lors de la suppression
                        apiReponse.Message = reponse.Message;
                    }
                }

                if (apiReponse.Success != 1)
                {
                    await _connector.Connection.OpenAsync();

                    // Enregistrement du scénario
                    string query = "INSERT INTO Scenarios_Chatbot (nom, dateModification) VALUES (@nom, @dateModification); SELECT last_insert_rowid();";

                    using (var command = await _connector.CreateCommandAsync(query, ("@nom", scenario.nom), ("@dateModification", DateTime.Now)))
                    {
                        // Récupération de l'id du scénario
                        long idScenario = (long)await command.ExecuteScalarAsync();


                        // Enregistrement de la question initiale
                        long idQuestion = await EnregistrerQuestion(scenario.questionInitiale, idScenario);

                        if (idQuestion != 0)
                        {
                            string query2 = "UPDATE Scenarios_Chatbot SET idQuestionInitiale = @idQuestion WHERE idScenario = @idScenario;";

                            using (var command2 = await _connector.CreateCommandAsync(query2, ("@idQuestion", idQuestion), ("@idScenario", idScenario)))
                            {
                                await command2.ExecuteNonQueryAsync();
                            }
                        }
                    }

                    apiReponse.Success = 0; // Succès
                    apiReponse.Message =Ressources.StringsServeur.confEnreScenario;
                }
            }
            catch (Exception e)
            {
                apiReponse.Success = 2; // Erreur
                apiReponse.Message =Ressources.StringsServeur.erreurEnregistrementScenario;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return apiReponse;
        }

        /// <summary>
        /// Enregistre récursivement l'arborecence des questions d'un scénario
        /// </summary>
        /// <param name="question">question à enregistrer</param>
        /// <param name="idScenario">id du scénario associé à la question</param>
        /// <returns>id de la question après insertion dans la bdd</returns>
        public async Task<long> EnregistrerQuestion(Question question, long idScenario)
        {
            long idQuestion = 0;

            // S'il y a une question associé à une réponse dans le dictionnaire
            if (question != null)
            {
                // Enregistrement de la question
                string query = "INSERT INTO Questions (intitule, idScenario, profondeur) VALUES (@intitule, @idScenario, @profondeur); SELECT last_insert_rowid();";

                using (var command = await _connector.CreateCommandAsync(query, ("@intitule", question.message), ("@idScenario", idScenario), ("@profondeur", question.profondeur)))
                {
                    // Récupération de l'id de la question
                    idQuestion = (long)await command.ExecuteScalarAsync();
                }

                // Enregistrement des transitions (réponses -> question suivante)
                foreach (var transition in question.transitions)
                {
                    // Enregistrement de la question suivante et récupération de son id
                    long idSuivant = await EnregistrerQuestion(transition.Value, idScenario);

                    // S'il y a une question suivante on associe la question (avec la réponse) à la question suivante, sinon on laisse idSuivant à NULL
                   
                        if (idSuivant != 0)
                        {
                            string query2 = "INSERT INTO Suivre (idQuestion, idSuivant, reponse, etatReponse) VALUES (@idQuestion, @idSuivant, @reponse, @etatReponse);";

                            using (var command = await _connector.CreateCommandAsync(query2, ("@idQuestion", idQuestion), ("@idSuivant", idSuivant), ("@reponse", transition.Key.message), ("@etatReponse", transition.Key.etat)))
                            {
                                await command.ExecuteNonQueryAsync();
                            }
                        }
                        else
                        {
                            string query2 = "INSERT INTO Suivre (idQuestion, reponse, etatReponse) VALUES (@idQuestion, @reponse, @etatReponse);";

                            using (var command = await _connector.CreateCommandAsync(query2, ("@idQuestion", idQuestion), ("@reponse", transition.Key.message), ("@etatReponse", transition.Key.etat)))
                            {
                                await command.ExecuteNonQueryAsync();
                            }
                        }
                    
                }
            }
            
            

            return idQuestion;
        }

        /// <summary>
        /// Supprime un scénario de la base de données
        /// </summary>
        /// <param name="idScenario">id du scénario à supprimer</param>
        /// <returns></returns>
        public async Task<ApiReponse> SupprimerScenario(int idScenario)
        {
            ApiReponse apiReponse = new ApiReponse();

            try
            {
                ApiReponse reponseVerif = await VerifierQuestionsScenario(idScenario);
                if (reponseVerif.Success == 0)
                {
                    await _connector.Connection.OpenAsync();
                    string query = "DELETE FROM Scenarios_Chatbot WHERE idScenario = @id;";

                    using (var command = await _connector.CreateCommandAsync(query, ("@id", idScenario)))
                    {
                        await command.ExecuteNonQueryAsync();
                    }

                    apiReponse.Success = 0; // Succès
                    apiReponse.Message = Ressources.StringsServeur.confSuppScenario;
                }
                else if (reponseVerif.Success == 1)
                {
                    apiReponse.Success = 1; // Contrainte de clé étrangère avec Conversations
                    apiReponse.Message = Ressources.StringsServeur.suppScenarioImpo;
                }
                else
                {
                    apiReponse.Success = 2; // Erreur vérification
                    apiReponse.Message = Ressources.StringsServeur.erreurVerifScenario;
                }
            }
            catch (Exception ex)
            {
                apiReponse.Success = 3; // Erreur générale
                apiReponse.Message = Ressources.StringsServeur.erreurSuppScenario + ex.Message;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return apiReponse;
        }

        /// <summary>
        /// Vérifie si un scénario est référencé dans Conversations
        /// </summary>
        /// <param name="idScenario"></param>
        /// <returns>Vrai s'il n'y a pas de référence dans Conversations</returns>
        public async Task<ApiReponse> VerifierQuestionsScenario(int idScenario)
        {
            ApiReponse reponse = new ApiReponse();

            try
            {
                await _connector.Connection.OpenAsync();

                // Requête pour récupérer les IDs des questions du scénario
                string queryQuestions = @"
                    SELECT idQuestion
                    FROM Questions
                    WHERE idScenario = @idScenario";

                using (var command = await _connector.CreateCommandAsync(queryQuestions, ("@idScenario", idScenario)))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        bool questionReferenced = false;

                        while (await reader.ReadAsync())
                        {
                            int idQuestion = reader.GetInt32(0);

                            // Vérification si la question est référencée dans Conversations
                            string queryCheck = @"
                                SELECT COUNT(*)
                                FROM Conversations
                                WHERE idQuestion = @idQuestion";

                            using (var commandCheck = await _connector.CreateCommandAsync(queryCheck, ("@idQuestion", idQuestion)))
                            {
                                int count = Convert.ToInt32(commandCheck.ExecuteScalar());
                                if (count > 0)
                                {
                                    questionReferenced = true;
                                }
                            }
                        }

                        if (!questionReferenced)
                        {
                            reponse.Success = 0; // Pas de référence
                            reponse.Message = "Le scénario n'est pas référencé dans Conversations.";
                        }
                        else
                        {
                            reponse.Success = 1; // Référencé
                            reponse.Message = "Le scénario est référencé dans une ou plusieurs conversation(s).";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la vérification des questions d'un scénario : " + ex.Message);
                reponse.Success = 2; // Erreur
                reponse.Message = "Erreur lors de la vérification des questions du scénario.";
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return reponse;
        }

        /// <summary>
        /// Charge un scénario spécifique par son ID, y compris ses questions et transitions.
        /// </summary>
        /// <param name="scenarioId">L'ID du scénario à charger.</param>
        /// <returns>Un objet <see cref="Scenario"/> contenant toutes les informations.</returns>
        public async Task<Scenario> RecupererScenario(int scenarioId)
        {
            await _connector.Connection.OpenAsync();

            var scenario = new Scenario();
            var questions = new Dictionary<int, Question>();

            // Step 1: Load Scenario and Initial Question
            string queryScenario = @"
                SELECT s.nom, s.dateModification, s.idQuestionInitiale, q.intitule, q.profondeur 
                FROM Scenarios_Chatbot s
                LEFT JOIN Questions q ON s.idQuestionInitiale = q.idQuestion
                WHERE s.idScenario = @ScenarioId";

            using (var command = await _connector.CreateCommandAsync(queryScenario, ("@ScenarioId", scenarioId)))
            using (var reader = await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    // Récupérer le nom du scénario
                    scenario.nom = reader.GetString(reader.GetOrdinal("nom"));

                    // Récupérer la date de modification, nullable
                    scenario.dateModification = reader.IsDBNull(reader.GetOrdinal("dateModification"))
                        ? null
                        : reader.GetDateTime(reader.GetOrdinal("dateModification"));

                    // Get the ID and message of the initial question
                    int? idQuestionInitiale = reader.IsDBNull(reader.GetOrdinal("idQuestionInitiale"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("idQuestionInitiale"));

                    string? intituleInitiale = reader.IsDBNull(reader.GetOrdinal("intitule"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("intitule"));

                    int profondeurInitiale = reader.IsDBNull(reader.GetOrdinal("profondeur"))
                        ? 0
                        : reader.GetInt32(reader.GetOrdinal("profondeur"));

                    if (idQuestionInitiale.HasValue && !string.IsNullOrEmpty(intituleInitiale))
                    {
                        var initialQuestion = new Question { message = intituleInitiale, profondeur = profondeurInitiale };
                        questions[idQuestionInitiale.Value] = initialQuestion;

                        // Set the initial question in the scenario
                        scenario.questionInitiale = initialQuestion;

                    }
                }
            }

            // Step 2: Load All Questions for the Scenario
            string queryQuestions = @"
                SELECT q.idQuestion, q.intitule, q.profondeur 
                FROM Questions q
                WHERE q.idScenario = @ScenarioId";

            using (var command = await _connector.CreateCommandAsync(queryQuestions, ("@ScenarioId", scenarioId)))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    int idQuestion = reader.GetInt32(reader.GetOrdinal("idQuestion"));
                    string intitule = reader.GetString(reader.GetOrdinal("intitule"));
                    int profondeur = reader.GetInt32(reader.GetOrdinal("profondeur"));

                    // Avoid overwriting the initial question if already loaded
                    if (!questions.ContainsKey(idQuestion))
                    {
                        questions[idQuestion] = new Question { message = intitule, profondeur = profondeur };
                    }
                }
            }

            // Step 3: Load Transitions for Questions
            string queryTransitions = @"
                SELECT s.idQuestion, s.reponse, s.idSuivant, s.etatReponse 
                FROM Suivre s
                JOIN Questions q ON s.idQuestion = q.idQuestion
                WHERE q.idScenario = @ScenarioId";

            using (var command = await _connector.CreateCommandAsync(queryTransitions, ("@ScenarioId", scenarioId)))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    int idQuestion = reader.GetInt32(reader.GetOrdinal("idQuestion"));

                    Reponse reponse = new Reponse
                    {
                        message = reader.GetString(reader.GetOrdinal("reponse")),
                        etat = (EtatReponse)reader.GetInt32(reader.GetOrdinal("etatReponse"))
                    };

                    int idSuivant = reader.GetInt32(reader.GetOrdinal("idSuivant"));

                    if (questions.ContainsKey(idQuestion) && questions.ContainsKey(idSuivant))
                    {
                        questions[idQuestion].AjouterTransition(reponse, questions[idSuivant]);
                    }
                }
            }

            // Add all questions to the scenario
            //scenario.questions = questions.Values.ToList();

            await _connector.Connection.CloseAsync();

            return scenario;
        }


    }
}
