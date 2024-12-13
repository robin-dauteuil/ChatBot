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
    public class ConversationDAO : ClientDAO, IConversationDAO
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
        /// Récupère la liste des prospects qui ont une conversation en cours.
        /// </summary>
        /// <param name="prospects">liste de prospect</param>
        /// <returns>liste de prospect qui ont une conversation en cours</returns>
        /// <exception cref="Exception"></exception>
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
        /// Insère un message envoyé par le chatbot dans la table Messages.
        /// </summary>
        /// <param name="contenuMessage">contenu du message</param>
        /// <param name="conversation">conversation du message</param>
        /// <returns>vrai si a réussi</returns>
        /// <exception cref="ExceptionReseau"></exception>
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
        /// Insère un message envoyé par un prospect dans la table Messages.
        /// </summary>
        /// <param name="contenuMessage">contenu du message</param>
        /// <param name="conversation">conversation du message</param>
        /// <returns>vrai si a réussi</returns>
        /// <exception cref="ExceptionReseau"></exception>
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
        /// met à jour la question actuelle dans la conversation.
        /// </summary>
        /// <param name="conversation">la conversation à mettre à jour</param>
        /// <param name="question">question actuelle</param>
        /// <returns>vrai si à réussi</returns>
        /// <exception cref="ExceptionReseau"></exception>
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
        /// Récupère la conversation en cours pour un prospect donné.
        /// </summary>
        /// <param name="idProspect">id du prospect</param>
        /// <returns></returns>
        /// <exception cref="ExceptionReseau">Erreur lors de la récupération de la conversation du prospect</exception>
        public async Task<Conversation> RecupererConversationProspectEnCours(int idProspect)
        {
            try
            {
                string url = $"{Constants.API_URL}/ConversationControlleur/RecupererConversationProspectEnCours?idProspect={idProspect}";
                HttpResponseMessage response = await client.GetAsync(url);
                ApiReponse<Conversation> apiReponse = await response.Content.ReadFromJsonAsync<ApiReponse<Conversation>>();
                Conversation conversation  = apiReponse.Data;
                return conversation;
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau($"Erreur lors de la récupération de la conversation du prospect : {ex.Message}");
            }
        }

        /// <summary>
        /// Récupère toutes les conversations pour un prospect donné.
        /// </summary>
        /// <param name="idProspect">id du prospect</param>
        /// <returns></returns>
        /// <exception cref="ExceptionReseau">si problème pour la récupération des conversations</exception>
        public async Task<List<Conversation>> RecupererToutesConversationsProspect(int idProspect)
        {
            try 
            { 
                string url = $"{Constants.API_URL}/ConversationControlleur/recupererToutesConversationsProspect?idProspect={idProspect}";
                HttpResponseMessage response = await client.GetAsync(url);
                ApiReponse<List<Conversation>> conversations = await response.Content.ReadFromJsonAsync<ApiReponse<List<Conversation>>>();
                List<Conversation> listeConversations = conversations.Data;
                return listeConversations;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw new ExceptionReseau($"Erreur lors de la récupération des conversations du prospect : {ex.Message}");
            }
        }
    }
}
