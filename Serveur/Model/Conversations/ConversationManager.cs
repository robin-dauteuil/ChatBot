using Serveur.Data;
using Serveur.Data.MockDaos;
using Serveur.Model.Scenarios;

namespace Serveur.Model.Conversations
{
    public class ConversationManager
    {
        /// <summary>
        /// Design pattern du Singleton
        /// </summary>
        private static ConversationManager instance;

        private IConversationDAO conversationDAO = new MockConversationDao();

        public static ConversationManager Instance
        {
            get
            {
                if (instance == null) instance = new ConversationManager();
                return instance;
            }
        }

        public Task<bool> InsererMessageChatBot(string contenuMessage, Conversation conversation)
        {
            return conversationDAO.InsererMessageChatBot(contenuMessage, conversation);
        }

        public Task<bool> InsererMessageProspect(string contenuMessage, Conversation conversation)
        {
            return conversationDAO.InsererMessageProspect(contenuMessage, conversation);
        }

        public Task<bool> MettreAJourQuestionActuelle(Conversation conversation, Question question)
        {
            return conversationDAO.MettreAJourQuestionActuelle(conversation, question);
        }

        public Task<Conversation?> RecupererConversationProspect(int idProspect)
        {
            return conversationDAO.RecupererConversationProspect(idProspect);
        }
    }
}
