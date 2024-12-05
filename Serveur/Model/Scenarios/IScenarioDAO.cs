using Serveur.Data;

namespace Serveur.Model.Scenarios
{

    /// <summary>
    /// Interface pour les opérations de données associées aux Scenarios.
    /// Définit les méthodes pour interagir avec les Scenarios dans la base de données.
    /// </summary>
    public interface IScenarioDAO
    {


        /// <summary>
        /// Récupère tous les scénarios disponibles, avec leurs questions et transitions.
        /// </summary>
        /// <returns>Une liste de tous les scénarios disponibles.</returns>
        Task<List<Scenario>> RecupererTousScenarios();



        /// <summary>
        /// Enregistre un scénario
        /// </summary>
        /// <param name="scenario"></param>
        /// <returns></returns>
        public Task<bool> EnregistrerScenario(Scenario scenario);


        /// <summary>
        /// Supprime un scénario de la base de données
        /// </summary>
        /// <param name="id">id du scénario à supprimer</param>
        /// <returns></returns>
        public Task<ApiReponse> SupprimerScenario(int idScenario);
    }
}
