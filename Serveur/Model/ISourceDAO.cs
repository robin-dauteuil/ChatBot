using MySqlConnector;

namespace Serveur.Model
{
    public interface ISourceDAO
    {

        public Task<List<string>> RécupererToutesSources();

        public Task<int> InsererSourceSiInexistante(string nomSource);

        public  Task<List<string>> RecupererSourcesDeProspect(int id);
    }
}
