using MySqlConnector;

namespace Serveur.Model.Prospects
{
    public interface ISourceDAO
    {

        public Task<List<string>> RécupererToutesSources();

        public Task<int> InsererSourceSiInexistante(string nomSource);

        public Task<List<string>> RecupererSourcesDeProspect(int id);
    }
}
