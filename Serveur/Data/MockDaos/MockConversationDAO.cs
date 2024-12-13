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

        public async Task<ApiReponse<Conversation>> RecupererConversationProspectEnCours(int idProspect)
        {
            //return await Task.FromResult(_conversations.FirstOrDefault(c => c.prospect.idProspect == idProspect));
            ApiReponse<Conversation> apiReponse = new ApiReponse<Conversation>();
            apiReponse.Success = 0;
            apiReponse.Message = "Conversation récupérée avec succès";
            apiReponse.Data = await Task.FromResult(_conversations.FirstOrDefault());
            return apiReponse;
        }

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

        public async Task<ApiReponse<List<Conversation>>> RecupererToutesConversationsProspect(int idProspect)
        {
            ApiReponse<List<Conversation>> apiReponse = new ApiReponse<List<Conversation>>();
            apiReponse.Success = 0;
            apiReponse.Message = "Conversations récupérées avec succès";
            List<Conversation> conversations = new List<Conversation>();
            apiReponse.Data = await Task.FromResult(_conversations);
            return apiReponse;
        }
    }
}

