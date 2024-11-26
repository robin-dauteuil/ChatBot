using Serveur.Data;
using Serveur.Model.Scenarios;

namespace Serveur.Model.Conversations
{
    public class ConversationManager
    {
        /// <summary>
        /// Design pattern du Singleton
        /// </summary>
        private static ConversationManager instance;

        private IConversationDAO conversationDAO = new ConversationDAO();

        public static ConversationManager Instance
        {
            get
            {
                if (instance == null) instance = new ConversationManager();
                return instance;
            }
        }
    }
}
