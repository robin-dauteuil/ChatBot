using Serveur.ChatBotProj.Data;
using Serveur.Data;
using Serveur.Model.Conversations;

namespace Serveur.Model.Campagnes
{
    public class CampagneManager
    {
        /// <summary>
        /// Design pattern du Singleton
        /// </summary>
        private static CampagneManager instance;

        private ICampagneDAO campagneDAO = new CampagneDAO();

        public static CampagneManager Instance
        {
            get
            {
                if (instance == null) instance = new CampagneManager();
                return instance;
            }
        }
    }
}
