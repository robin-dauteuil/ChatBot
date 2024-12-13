using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;

namespace Serveur.Data.MockDaos
{
    public class MockConversationDao : IConversationDAO
    {
        private readonly List<Conversation> _conversations;

        /// <summary>
        /// Constructeur : Initialise la liste des conversations avec des données mock.
        /// </summary>
        public MockConversationDao()
        {
            _conversations = new List<Conversation>();
            Conversation conversation = new Conversation(1, EtatConversation.EnCours, new List<Message>
            {
                new Message(1, "Bonjour, voulez vous faire estimer votre bien immobilier ?", DateTime.Now, false, false),
                new Message(2, "Oui", DateTime.Now, true, false),
                new Message(3, "De quelle surface disposez vous ?", DateTime.Now, false, false)
            }, new Question("De quelle surface disposez vous ?"));
            //conversation.questionActuelle.AjouterTransition("", new Question("Voulez vous prendre un rendez-vous ?"));

            _conversations.Add(conversation);

        }

        /// <summary>
        /// Récupère la conversation en cours pour un prospect donné.
        /// </summary>
        /// <param name="idProspect">L'ID du prospect pour lequel récupérer la conversation.</param>
        /// <returns>Une instance de Conversation si trouvée, sinon null.</returns>
        public async Task<ApiReponse<Conversation>> RecupererConversationProspectEnCours(int idProspect)
        {
            //return await Task.FromResult(_conversations.FirstOrDefault(c => c.prospect.idProspect == idProspect));
            ApiReponse<Conversation> apiReponse = new ApiReponse<Conversation>();
            apiReponse.Success = 0;
            apiReponse.Message = "Conversation récupérée avec succès";
            apiReponse.Data = await Task.FromResult(_conversations.FirstOrDefault());
            return apiReponse;
        }

        /// <summary>
        /// Met à jour la question actuelle d'une conversation donnée.
        /// </summary>
        /// <param name="conversation">La conversation à mettre à jour.</param>
        /// <param name="question">La nouvelle question actuelle.</param>
        /// <returns>True si la mise à jour a été effectuée avec succès.</returns>
        public async Task<bool> MettreAJourQuestionActuelle(Conversation conversation, Question question)
        {
            var conversationExistante = _conversations.FirstOrDefault();
            if (conversationExistante != null)
            {
                conversationExistante.questionActuelle = question;
                return await Task.FromResult(true);
            }
            return await Task.FromResult(false);
        }

        /// <summary>
        /// Insère un message envoyé par un prospect dans la liste des messages de la conversation.
        /// </summary>
        /// <param name="contenuMessage">Le contenu du message.</param>
        /// <param name="conversation">La conversation associée.</param>
        /// <returns>True si l'insertion est réussie.</returns>
        public async Task<bool> InsererMessageProspect(string contenuMessage, Conversation conversation)
        {
            var conversationExistante = _conversations.FirstOrDefault(c => c.id == conversation.id);
            if (conversationExistante != null)
            {
                conversationExistante.messages.Add(new Message(conversationExistante.messages.Count + 1, contenuMessage, DateTime.Now, true, false));
                return await Task.FromResult(true);
            }
            return await Task.FromResult(false);
        }

        /// <summary>
        /// Insère un message envoyé par le chatbot ou une autre source dans la liste des messages de la conversation.
        /// </summary>
        /// <param name="contenuMessage">Le contenu du message.</param>
        /// <param name="conversation">La conversation associée.</param>
        /// <returns>True si l'insertion est réussie.</returns>
        public async Task<bool> InsererMessageChatBot(string contenuMessage, Conversation conversation)
        {
            var conversationExistante = _conversations.FirstOrDefault();
            if (conversationExistante != null)
            {
                conversationExistante.messages.Add(new Message(conversationExistante.messages.Count + 1, contenuMessage, DateTime.Now, false, false));
                return await Task.FromResult(true);
            }
            return await Task.FromResult(false);
        }

        

        public Task<bool> TerminerConversationEtMettreAJourStatut(int idProspect, Statut nouveauStatut)
        {
            throw new NotImplementedException();
        }

        public Task<bool> VerifierSiReponseAttendue(Conversation conversation)
        {
            throw new NotImplementedException();
        }


        public Task<Conversation?> RecupererConversationProspect(int idProspect)
        {
            throw new NotImplementedException();
        }

        public Task<bool> TerminerConversation(int idProspect)
        {
            throw new NotImplementedException();
        }

    }
}

