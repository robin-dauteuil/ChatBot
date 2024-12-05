using Serveur.Data;

namespace Serveur.Model.Scenarios
{
    /// <summary>
    /// Classe responsable de la gestion des scénarios dans le système.
    /// Fournit des fonctionnalités pour récupérer, enregistrer et gérer les scénarios.
    /// </summary>
    public class ScenarioManager
    {
        /// <summary>
        /// Design pattern du Singleton
        /// </summary>
        private static ScenarioManager instance;

        private IScenarioDAO scenarioDAO = new ScenarioDAO();

        public static ScenarioManager Instance
        {
            get
            {
                if (instance == null) instance = new ScenarioManager();
                return instance;
            }
        }

        /// <summary>
        /// Enregistre un scénario
        /// </summary>
        /// <param name="scenario"></param>
        /// <returns></returns>
        public async Task<ApiReponse> EnregistrerScenario(Scenario scenario)
        {
            return await scenarioDAO.EnregistrerScenario(scenario);
        }

        /// <summary>
        /// Récupère tous les scénarios
        /// </summary>
        /// <returns></returns>
        public async Task<List<Scenario>> RecupererTousScenarios()
        {
            return await scenarioDAO.RecupererTousScenarios();
        }

        /// <summary>
        /// Supprime un scénario
        /// </summary>
        /// <param name="idScenario"></param>
        /// <returns></returns>
        public async Task<ApiReponse> SupprimerScenario(int idScenario)
        {
            return await scenarioDAO.SupprimerScenario(idScenario);
        }

        /// <summary>
        /// Vérifie si un scénario est référencé dans Conversations
        /// </summary>
        /// <param name="idScenario"></param>
        /// <returns>Vrai s'il n'y a pas de référence dans Conversations</returns>
        public async Task<ApiReponse> VerifierQuestionsScenario(int idScenario)
        {
            return await scenarioDAO.VerifierQuestionsScenario(idScenario);
        }
    }
}
