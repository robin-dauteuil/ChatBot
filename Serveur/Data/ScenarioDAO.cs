using Serveur.Data.ConnexionBDD;
using Serveur.Model.Scenarios;

namespace Serveur.Data
{
    public class ScenarioDAO : IScenarioDAO
    {
        private IBDDConnector _connector = new BDDConnectorSQLite();
        public ScenarioDAO()
        {
        }
    }
}
