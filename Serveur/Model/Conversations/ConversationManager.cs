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
        /// Insère un message envoyé par une autre source (chatbot, conseiller, etc.) dans la table Messages.
        /// </summary>
        /// <param name="contenuMessage">Le contenu du message.</param>
        /// <param name="conversation">La conversation associée au message.</param>
        /// <returns>True si l'insertion est réussie, false sinon.</returns>
        public Task<bool> InsererMessageChatBot(string contenuMessage, Conversation conversation)
        {
            return conversationDAO.InsererMessageChatBot(contenuMessage, conversation);
        }

        /// <summary>
        /// Insère un message envoyé par un prospect dans la table Messages.
        /// </summary>
        /// <param name="contenuMessage">Le contenu du message.</param>
        /// <param name="conversation">La conversation associée au message.</param>
        /// <returns>True si l'insertion est réussie, false sinon.</returns>
        public Task<bool> InsererMessageProspect(string contenuMessage, Conversation conversation)
        {
            return conversationDAO.InsererMessageProspect(contenuMessage, conversation);
        }

        /// <summary>
        /// Met à jour la question actuelle d'une conversation donnée dans la base de données.
        /// </summary>
        /// <param name="conversation">La conversation à mettre à jour.</param>
        /// <param name="question">La nouvelle question actuelle à associer à la conversation.</param>
        /// <returns>
        /// Un booléen indiquant si la mise à jour a été effectuée avec succès.
        /// </returns>
        public Task<bool> MettreAJourQuestionActuelle(Conversation conversation, Question question)
        {
            return conversationDAO.MettreAJourQuestionActuelle(conversation, question);
        }

        /// <summary>
        /// Récupère la conversation en cours pour un prospect donné.
        /// </summary>
        /// <param name="idProspect">L'ID du prospect pour lequel récupérer la conversation.</param>
        /// <returns>
        /// Une instance de <see cref="Conversation"/> si une conversation active est trouvée pour le prospect
        /// </returns>
        public Task<ApiReponse<Conversation>> RecupererConversationProspectEnCours(int idProspect)
        {
            return conversationDAO.RecupererConversationProspectEnCours(idProspect);
        }

        /// <summary>
        /// Récupère toutes les conversations pour un prospect donné.
        /// </summary>
        /// <param name="idProspect">id du prospect</param>
        /// <returns>La liste des conversations du prospect</returns>
        public Task<ApiReponse<List<Conversation>>> RecupererToutesConversationsProspect(int idProspect)
        {
            return conversationDAO.RecupererToutesConversationsProspect(idProspect);
        }
    }
}
