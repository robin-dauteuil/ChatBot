namespace Serveur.Model.Scenarios
{

    /// <summary>
    /// Interface pour les opérations de données associées aux Scenarios.
    /// Définit les méthodes pour interagir avec les Scenarios dans la base de données.
    /// </summary>
    public interface IScenarioDAO
    {
        /// <summary>
        /// Charge un scénario spécifique à partir de son ID, y compris ses questions et transitions.
        /// </summary>
        /// <param name="scenarioId">L'ID du scénario à charger.</param>
        /// <returns>Le scénario chargé, y compris ses questions et transitions.</returns>
        Task<Scenario> RecupererScenario(int scenarioId);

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



    }
}
