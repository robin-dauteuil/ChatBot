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

        private IScenarioDAO scenarioDAO;


        /// <summary>
        /// Initialise l'instance unique de ScenarioManager
        /// </summary>
        /// <param name="scenarioDAO">Dépendance pour accéder aux scénarios</param>
        public static ScenarioManager Initialize(IScenarioDAO scenarioDAO)
        {
            if (instance != null)
            {
                throw new InvalidOperationException("ScenarioManager a déjà été initialisé.");
            }
            instance = new ScenarioManager(scenarioDAO);
            return instance;
        }


        /// <summary>
        /// Instance unique de ScenarioManager
        /// </summary>
        public static ScenarioManager Instance
        {
            get
            {
                return instance;
            }
        }

        /// <summary>
        /// Constructeur privé pour empêcher l'instanciation directe
        /// </summary>
        private ScenarioManager(IScenarioDAO scenarioDAO)
        {
            this.scenarioDAO = scenarioDAO;
        }

        /// <summary>
        /// Enregistre un scénario
        /// </summary>
        /// <param name="scenario"></param>
        /// <returns>ApiReponse contenant le message et le code d'erreur ou de succes</returns>
        public async Task<ApiReponse> EnregistrerScenario(Scenario scenario)
        {
            return await scenarioDAO.EnregistrerScenario(scenario);
        }

        /// <summary>
        /// Récupère tous les scénarios
        /// </summary>
        /// <returns>Liste de Scenario</returns>
        public async Task<List<Scenario>> RecupererTousScenarios()
        {
            return await scenarioDAO.RecupererTousScenarios();
        }

        /// <summary>
        /// Supprime un scénario
        /// </summary>
        /// <param name="idScenario"></param>
        /// <returns>ApiReponse contenant le message et le code d'erreur ou de succes</returns>
        public async Task<ApiReponse> SupprimerScenario(int idScenario)
        {
            return await scenarioDAO.SupprimerScenario(idScenario);
        }

        /// <summary>
        /// Vérifie si un scénario est référencé dans Conversations
        /// </summary>
        /// <param name="idScenario">int id du Scenario</param>
        /// <returns>Vrai s'il n'y a pas de référence dans Conversations</returns>
        public async Task<ApiReponse> VerifierQuestionsScenario(int idScenario)
        {
            return await scenarioDAO.VerifierQuestionsScenario(idScenario);
        }
    }
}
