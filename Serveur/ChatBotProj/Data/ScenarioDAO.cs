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

            // Step 1: Load Questions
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

                    var question = new Question { Message = intitule };
                    questions[idQuestion] = question;

                    // Set the initial question if it’s the first in the scenario
                    if (scenario.QuestionInitiale == null)
                    {
                        scenario.QuestionInitiale = question;
                        scenario.QuestionActuelle = question;
                    }
                }
            }

            // Step 2: Load Transitions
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
