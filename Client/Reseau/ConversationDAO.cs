using Client.Exceptions;
using Client.Model.Conversationss;
using Client.Model.Scenarioss;
using System.Net.Http;
using System.Net.Http.Json;

namespace Client.Reseau
{
    /// <summary>
    /// Classe pour gérer les opérations réseau liées aux conversations.
    /// </summary>
    public class ConversationDAO : IConversationDAO
    {
        /// <summary>
        /// Client HTTP.
        /// </summary>
        private readonly HttpClient client;

        /// <summary>
        /// Constructeur par défaut.
        /// </summary>
        public ConversationDAO()
        {
            this.client = new HttpClient();
        }

        /// <summary>
        /// Insère un message envoyé par le chatbot dans une conversation.
        /// </summary>
        public async Task<bool> InsererMessageChatBot(string contenuMessage, Conversation conversation)
        {
            try
            {
                string url = $"{Constants.API_URL}/ConversationControlleur/InsererMessageChatBot?contenuMessage={contenuMessage}";
                HttpResponseMessage response = await client.PostAsJsonAsync(url, conversation);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau($"Erreur lors de l'insertion du message chatbot : {ex.Message}");
            }
        }

        /// <summary>
        /// Insère un message envoyé par le prospect dans une conversation.
        /// </summary>
        public async Task<bool> InsererMessageProspect(string contenuMessage, Conversation conversation)
        {
            try
            {
                string url = $"{Constants.API_URL}/ConversationControlleur/InsererMessageProspect?contenuMessage={Uri.EscapeDataString(contenuMessage)}";
                HttpResponseMessage response = await client.PostAsJsonAsync(url, conversation);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau($"Erreur lors de l'insertion du message prospect : {ex.Message}");
            }
        }

        /// <summary>
        /// Met à jour la question actuelle d'une conversation.
        /// </summary>
        public async Task<bool> MettreAJourQuestionActuelle(Conversation conversation, Question question)
        {
            try
            {
                string url = $"{Constants.API_URL}/ConversationControlleur/MettreAJourQuestionActuelle";
                var payload = new { conversation, question }; // Anonyme pour envoyer les deux objets en même temps
                HttpResponseMessage response = await client.PutAsJsonAsync(url, payload);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau($"Erreur lors de la mise à jour de la question actuelle : {ex.Message}");
            }
        }

        /// <summary>
        /// Récupère une conversation pour un prospect donné.
        /// </summary>
        public async Task<Conversation?> RecupererConversationProspect(int idProspect)
        {
            try
            {
                string url = $"{Constants.API_URL}/ConversationControlleur/RecupererConversationProspect?idProspect={idProspect}";
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Conversation>();
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau($"Erreur lors de la récupération de la conversation du prospect : {ex.Message}");
            }
        }

    }
}
