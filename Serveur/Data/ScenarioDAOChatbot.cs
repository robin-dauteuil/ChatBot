using Serveur.ChatBotProj;
using Serveur.Data.ConnexionBDD;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Question = Serveur.ChatBotProj.QuestionChatbot;
using Scenario = Serveur.ChatBotProj.ScenarioChatbot;

namespace Serveur.Data
{
    public class ScenarioDAOChatbot
    {
        private IBDDConnector _connector = new BDDConnectorSQLite();

        public async Task<Scenario> LoadScenarioAsync(int scenarioId)
        {
            await _connector.Connection.OpenAsync();

            var scenario = new Scenario();
            var questions = new Dictionary<int, Question>();

            // Step 1: Load Scenario and Initial Question
            string queryScenario = @"
                SELECT s.idQuestionInitiale, q.intitule 
                FROM Scenarios_Chatbot s
                LEFT JOIN Questions q ON s.idQuestionInitiale = q.idQuestion
                WHERE s.idScenario = @ScenarioId";

            using (var command = await _connector.CreateCommandAsync(queryScenario, ("@ScenarioId", scenarioId)))
            using (var reader = await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    // Get the ID and message of the initial question
                    int? idQuestionInitiale = reader.IsDBNull(reader.GetOrdinal("idQuestionInitiale"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("idQuestionInitiale"));

                    string? intituleInitiale = reader.IsDBNull(reader.GetOrdinal("intitule"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("intitule"));

                    if (idQuestionInitiale.HasValue && !string.IsNullOrEmpty(intituleInitiale))
                    {
                        var initialQuestion = new Question { message = intituleInitiale };
                        questions[idQuestionInitiale.Value] = initialQuestion;

                        // Set the initial question in the scenario
                        scenario.questionInitiale = initialQuestion;
                        scenario.questionActuelle = initialQuestion;
                    }
                }
            }

            // Step 2: Load All Questions for the Scenario
            string queryQuestions = @"
                SELECT q.idQuestion, q.intitule 
                FROM Questions q
                WHERE q.idScenario = @ScenarioId";

            using (var command = await _connector.CreateCommandAsync(queryQuestions, ("@ScenarioId", scenarioId)))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    int idQuestion = reader.GetInt32(reader.GetOrdinal("idQuestion"));
                    string intitule = reader.GetString(reader.GetOrdinal("intitule"));

                    // Avoid overwriting the initial question if already loaded
                    if (!questions.ContainsKey(idQuestion))
                    {
                        questions[idQuestion] = new Question { message = intitule };
                    }
                }
            }

            // Step 3: Load Transitions for Questions
            string queryTransitions = @"
                SELECT s.idQuestion, s.reponse, s.idSuivant 
                FROM Suivre s
                JOIN Questions q ON s.idQuestion = q.idQuestion
                WHERE q.idScenario = @ScenarioId";

            using (var command = await _connector.CreateCommandAsync(queryTransitions, ("@ScenarioId", scenarioId)))
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    int idQuestion = reader.GetInt32(reader.GetOrdinal("idQuestion"));
                    string responseText = reader.GetString(reader.GetOrdinal("reponse"));
                    int idSuivant = reader.GetInt32(reader.GetOrdinal("idSuivant"));

                    // Parse ENUM_REPONSES from the database string
                    ENUM_REPONSES response = Enum.TryParse(responseText, true, out ENUM_REPONSES parsedResponse)
                        ? parsedResponse
                        : ENUM_REPONSES.TOUTES;

                    if (questions.ContainsKey(idQuestion) && questions.ContainsKey(idSuivant))
                    {
                        questions[idQuestion].AjouterTransition(response, questions[idSuivant]);
                    }
                }
            }

            // Add all questions to the scenario
            scenario.questions = questions.Values.ToList();

            await _connector.Connection.CloseAsync();

            return scenario;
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
                SELECT s.idScenario, s.nom, s.idQuestionInitiale, q.intitule AS intituleInitiale
                FROM Scenarios_Chatbot s
                LEFT JOIN Questions q ON s.idQuestionInitiale = q.idQuestion";

                using (var command = await _connector.CreateCommandAsync(queryScenarios))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idScenario = reader.GetInt32(reader.GetOrdinal("idScenario"));
                        string nom = reader.GetString(reader.GetOrdinal("nom"));

                        // Créer un nouveau scénario
                        var scenario = new Scenario { id = idScenario, nom = nom };
                        scenarios.Add(scenario);

                        // Gérer la question initiale
                        if (!reader.IsDBNull(reader.GetOrdinal("idQuestionInitiale")) &&
                            !reader.IsDBNull(reader.GetOrdinal("intituleInitiale")))
                        {
                            int idQuestionInitiale = reader.GetInt32(reader.GetOrdinal("idQuestionInitiale"));
                            string intituleInitiale = reader.GetString(reader.GetOrdinal("intituleInitiale"));

                            var initialQuestion = new Question { id = idQuestionInitiale, message = intituleInitiale };
                            questionsDictionary[idQuestionInitiale] = initialQuestion;

                            scenario.questionInitiale = initialQuestion;
                            scenario.questionActuelle = initialQuestion;
                        }
                    }
                }

                // Étape 2 : Charger toutes les questions
                string queryQuestions = @"
                SELECT q.idQuestion, q.intitule, q.idScenario
                FROM Questions q";

                using (var command = await _connector.CreateCommandAsync(queryQuestions))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idQuestion = reader.GetInt32(reader.GetOrdinal("idQuestion"));
                        string intitule = reader.GetString(reader.GetOrdinal("intitule"));
                        int idScenario = reader.GetInt32(reader.GetOrdinal("idScenario"));

                        // Éviter d'écraser les questions initiales déjà chargées
                        if (!questionsDictionary.ContainsKey(idQuestion))
                        {
                            questionsDictionary[idQuestion] = new Question { id = idQuestion, message = intitule };
                        }

                        // Associer les questions aux scénarios
                        var scenario = scenarios.FirstOrDefault(s => s.id == idScenario);
                        if (scenario != null)
                        {
                            scenario.questions.Add(questionsDictionary[idQuestion]);
                        }
                    }
                }

                // Étape 3 : Charger toutes les transitions
                string queryTransitions = @"
                SELECT s.idQuestion, s.reponse, s.idSuivant
                FROM Suivre s";

                using (var command = await _connector.CreateCommandAsync(queryTransitions))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int idQuestion = reader.GetInt32(reader.GetOrdinal("idQuestion"));
                        string responseText = reader.GetString(reader.GetOrdinal("reponse"));
                        int idSuivant = reader.GetInt32(reader.GetOrdinal("idSuivant"));

                        // Parse ENUM_REPONSES
                        ENUM_REPONSES response = Enum.TryParse(responseText, true, out ENUM_REPONSES parsedResponse)
                            ? parsedResponse
                            : ENUM_REPONSES.TOUTES;

                        // Ajouter la transition si les questions existent
                        if (questionsDictionary.ContainsKey(idQuestion) && questionsDictionary.ContainsKey(idSuivant))
                        {
                            questionsDictionary[idQuestion].AjouterTransition(response, questionsDictionary[idSuivant]);
                        }
                    }
                }
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            // Initialiser les questions initiales et actuelles pour les scénarios sans questions initiales explicites
            foreach (var scenario in scenarios)
            {
                if (scenario.questionInitiale == null && scenario.questions.Any())
                {
                    var firstQuestion = scenario.questions.First();
                    scenario.questionInitiale = firstQuestion;
                    scenario.questionActuelle = firstQuestion;
                }
            }

            return scenarios;
        }

    }

}
