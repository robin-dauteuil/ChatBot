using Serveur.Data;

namespace Serveur.Model.Scenarios
{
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
        public async Task<bool> EnregistrerScenario(Scenario scenario)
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
    }
}
