using Client.Model.Conversationss;
using Client.Model.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Client.Exceptions;
using Client.Model.Scenarioss;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;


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
        /// Récupère les prospects ayant une conversation en cours via l'API.
        /// </summary>
        /// <param name="prospects">Liste des prospects à vérifier.</param>
        /// <returns>Liste des prospects avec une conversation en cours.</returns>
        public async Task<List<Prospect>> RecupererProspectsAvecConversationEnCours(List<Prospect> prospects)
        {

            try
            {
                // Appel à l'API avec les prospects en tant que corps de requête
                var response = await client.PostAsJsonAsync(Constants.API_URL + "/ConversationControlleur/RecupererProspectsAvecConversationEnCours", prospects);


                // Désérialisation de la réponse en une liste de prospects
                List<Prospect> prospectsAvecConversation = await response.Content.ReadFromJsonAsync<List<Prospect>>() ?? new List<Prospect>();
                return prospectsAvecConversation;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des prospects : {ex.Message}");
                throw new Exception("Erreur lors de la communication avec le serveur.");
            }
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
        public async Task<Conversation?> RecupererConversationProspectEnCours(int idProspect)
        {
            try
            {
                string url = $"{Constants.API_URL}/ConversationControlleur/RecupererConversationProspectEnCours?idProspect={idProspect}";
                HttpResponseMessage response = await client.GetAsync(url);
                ApiReponse apiReponse = await response.Content.ReadFromJsonAsync<ApiReponse>();
                Conversation? conversation  = JsonSerializer.Deserialize<Conversation>((JsonElement)apiReponse.Data);
                return conversation;
                
                
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau($"Erreur lors de la récupération de la conversation du prospect : {ex.Message}");
            }
        }
    }
}
