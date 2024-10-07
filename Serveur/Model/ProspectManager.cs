using Model;
using Serveur.Data;

namespace Serveur.Model
{
    public class ProspectManager
    {

        /// <summary>
        /// Design pattern du Singleton
        /// </summary>
        private static ProspectManager instance;

        private IProspectDAO prospectDAO = new ProspectDAO();

        public static ProspectManager Instance
        {
            get
            {
                if (instance == null) instance = new ProspectManager();
                return instance;
            }
        }


        public IEnumerable<Prospect> RecupererTousProspects()
        {
            return prospectDAO.RécupererTousProspects();
        }



    }
}
