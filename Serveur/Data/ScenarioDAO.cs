using Serveur.Data.ConnexionBDD;
using Serveur.Model.Scenarios;

namespace Serveur.Data
{
    public class ScenarioDAO : IScenarioDAO
    {
        private IBDDConnector _connector;

        public ScenarioDAO()
        {
            _connector = new BDDConnectorSQLite();
        }

        /// <summary>
        /// Enregistre un scénario dans la base de données
        /// </summary>
        /// <param name="scenario"></param>
        /// <returns></returns>
        public async Task<bool> EnregistrerScenario(Scenario scenario)
        {
            bool result = false;

            try
            {
                await _connector.Connection.OpenAsync();

                // Enregistrement du scénario
                string query = "INSERT INTO Scenarios_Chatbot (nom) VALUES (@nom); SELECT last_insert_rowid();";

                using (var command = await _connector.CreateCommandAsync(query, ("@nom", scenario.nom)))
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

                result = true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Erreur lors de l'enregistrement d'un scénario : " + e.Message);
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return result;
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

            try
            {
                // S'il y a une question associé à une réponse dans le dictionnaire
                if (question != null)
                {
                    // Enregistrement de la question
                    string query = "INSERT INTO Questions (intitule) VALUES (@intitule); SELECT last_insert_rowid();";

                    using (var command = await _connector.CreateCommandAsync(query, ("@intitule", question.message)))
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
                            string query2 = "INSERT INTO Suivre (idQuestion, idSuivant, reponse) VALUES (@idQuestion, @idSuivant, @reponse);";

                            using (var command = await _connector.CreateCommandAsync(query2, ("@idQuestion", idQuestion), ("@idSuivant", idSuivant), ("@reponse", transition.Key)))
                            {
                                await command.ExecuteNonQueryAsync();
                            }
                        }
                        else
                        {
                            string query2 = "INSERT INTO Suivre (idQuestion, reponse) VALUES (@idQuestion, @reponse);";

                            using (var command = await _connector.CreateCommandAsync(query2, ("@idQuestion", idQuestion), ("@reponse", transition.Key)))
                            {
                                await command.ExecuteNonQueryAsync();
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Erreur lors de l'enregistrement d'une question d'un scénario : " + e.Message);
            }

            return idQuestion;
        }
    }
}
