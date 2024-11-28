namespace Serveur.Model.Scenarios
{
    public interface IScenarioDAO
    {
        /// <summary>
        /// Enregistre un scénario
        /// </summary>
        /// <param name="scenario"></param>
        /// <returns></returns>
        public Task<bool> EnregistrerScenario(Scenario scenario);
    }
}
