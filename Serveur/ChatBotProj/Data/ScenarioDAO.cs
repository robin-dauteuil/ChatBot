using ChatBotProj;
using Serveur.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot.Data
{
    public class ScenarioDAO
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
                        ? (int?)null
                        : reader.GetInt32(reader.GetOrdinal("idQuestionInitiale"));

                    string? intituleInitiale = reader.IsDBNull(reader.GetOrdinal("intitule"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("intitule"));

                    if (idQuestionInitiale.HasValue && !string.IsNullOrEmpty(intituleInitiale))
                    {
                        var initialQuestion = new Question { Message = intituleInitiale };
                        questions[idQuestionInitiale.Value] = initialQuestion;

                        // Set the initial question in the scenario
                        scenario.QuestionInitiale = initialQuestion;
                        scenario.QuestionActuelle = initialQuestion;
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
                        questions[idQuestion] = new Question { Message = intitule };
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
            scenario.Questions = questions.Values.ToList();

            await _connector.Connection.CloseAsync();

            return scenario;
        }

    }




}
