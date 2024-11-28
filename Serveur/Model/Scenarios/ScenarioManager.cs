using Serveur.Data;

namespace Serveur.Model.Scenarios
{
    public class ScenarioManager
    {
        /// <summary>
        /// Design pattern du Singleton
        /// </summary>
        private static ScenarioManager instance;

        //private IScenarioDAO scenarioDAO = new ScenarioDAO();

        public static ScenarioManager Instance
        {
            get
            {
                if (instance == null) instance = new ScenarioManager();
                return instance;
            }
        }
    }
}
