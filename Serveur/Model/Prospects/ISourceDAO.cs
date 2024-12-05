using MySqlConnector;
using Serveur.Data;

namespace Serveur.Model.Prospects
{
    public interface ISourceDAO
    {

        public Task<ApiReponse> RécupererToutesSources();

        public Task<int> InsererSourceSiInexistante(string nomSource);

        public Task<List<string>> RecupererSourcesDeProspect(int id);
    }
}
