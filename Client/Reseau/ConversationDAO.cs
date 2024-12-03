using Client.Model.Conversationss;
using Client.Model.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Client.Reseau
{
    public class ConversationDAO : IConversationDAO
    {
        /// <summary>
        /// Client http
        /// </summary>
        private HttpClient client;

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public ConversationDAO()
        {
            //HttpClientHandler handler = new HttpClientHandler();
            //handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            //{
            //    // Compare the server's fingerprint to the known fingerprint
            //    if (cert.GetCertHashString() == "B1ECCA8AA49E72D3A05376DA5B8700B1F9A5B72C")
            //    {
            //        return true;
            //    }
            //    return false;
            //};
            //this.client = new HttpClient(handler);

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
                var response = await client.PostAsJsonAsync(Constants.API_URL+ "/ConversationControlleur/RecupererProspectsAvecConversationEnCours", prospects);


                // Désérialisation de la réponse en une liste de prospects
                return await response.Content.ReadFromJsonAsync<List<Prospect>>() ?? new List<Prospect>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des prospects : {ex.Message}");
                throw new Exception("Erreur lors de la communication avec le serveur.");
            }
        }
    }
}
