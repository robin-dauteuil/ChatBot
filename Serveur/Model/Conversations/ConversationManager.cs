using Serveur.Data;
using Serveur.Model.Prospects;
using Serveur.Data.MockDaos;

using Serveur.Model.Scenarios;

namespace Serveur.Model.Conversations
{
    /// <summary>
    /// Gestionnaire de conversations
    /// </summary>
    public class ConversationManager
    {
        /// <summary>
        /// Design pattern du Singleton
        /// </summary>
        private static ConversationManager instance;

        private IConversationDAO conversationDAO;

        /// <summary>
        /// Instance unique de ConversationManager
        /// </summary>
        public static ConversationManager Instance
        {
            get
            {
                return instance;
            }
        }


        private ConversationManager(IConversationDAO conversationDAO)
        {
            this.conversationDAO = conversationDAO;
        }


        /// <summary>
        /// Initialise l'instance unique de ScenarioManager
        /// </summary>
        /// <param name="scenarioDAO">Dépendance pour accéder aux scénarios</param>
        /// <exception cref="InvalidOperationException">Si l'instance a déjà été initialisée</exception>"
        public static ConversationManager Initialize(IConversationDAO scenarioDAO)
        {
            if (instance != null)
            {
                throw new InvalidOperationException();
            }
            instance = new ConversationManager(scenarioDAO);
            return instance;
        }



        /// <summary>
        /// Filtre une liste de prospects pour récupérer ceux qui ont une conversation en cours.
        /// </summary>
        /// <param name="prospects">Liste de prospects à vérifier.</param>
        /// <returns>Liste de prospects ayant une conversation en cours.</returns>
        public async Task<List<Prospect>> RecupererProspectsAvecConversationEnCours(List<Prospect> prospects)
        {
            var prospectsAvecConversation = new List<Prospect>();

            foreach (var prospect in prospects)
            {
                ApiReponse<Conversation> apiReponse = await conversationDAO.RecupererConversationProspectEnCours(prospect.idProspect);
                Conversation conversation = apiReponse.Data;
                if (conversation != null && conversation.etat == EtatConversation.EnCours)
                {
                    prospect.conversations.Add(conversation);
                    prospectsAvecConversation.Add(prospect);
                }
            }

            return prospectsAvecConversation;
        }

        /// <summary>
        ///Insère un message du chatbotdans une conversation
        /// </summary>
        /// <param name="contenuMessage">contenu du message</param>
        /// <param name="conversation">Conversation du message</param>
        /// <returns></returns>
        public Task<bool> InsererMessageChatBot(string contenuMessage, Conversation conversation)
        {
            return conversationDAO.InsererMessageChatBot(contenuMessage, conversation);
        }


        /// <summary>
        /// Insère un message du prospect dans une conversation
        /// </summary>
        /// <param name="contenuMessage">contenu du message</param>
        /// <param name="conversation">Conversation du message</param>
        /// <returns></returns>
        public Task<bool> InsererMessageProspect(string contenuMessage, Conversation conversation)
        {
            return conversationDAO.InsererMessageProspect(contenuMessage, conversation);
        }

        /// <summary>
        /// Met à jour la Question acutelle d'une conversation
        /// </summary>
        /// <param name="conversation">la Conversation de la Question</param>
        /// <param name="question">nouvelle Question actuelle</param>
        /// <returns></returns>
        public Task<bool> MettreAJourQuestionActuelle(Conversation conversation, Question question)
        {
            return conversationDAO.MettreAJourQuestionActuelle(conversation, question);
        }

        /// <summary>
        /// Récupère la conversation en cours d'un prospect
        /// </summary>
        /// <param name="idProspect">id du prospect</param>
        /// <returns>la Conversation en cours</returns>
        public Task<ApiReponse<Conversation>> RecupererConversationProspectEnCours(int idProspect)
        {
            return conversationDAO.RecupererConversationProspectEnCours(idProspect);
        }
    }
}
