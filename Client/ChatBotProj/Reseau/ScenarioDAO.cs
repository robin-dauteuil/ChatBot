using Client.ChatBotProj.Model;
using Client.Exceptions;
using Client.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.Reseau
{
    internal class ScenarioDAO : IScenarioDAO
    {
        /// <summary>
        /// Client http
        /// </summary>
        private HttpClient client;

        private ServiceChiffrement serviceChiffrement;

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public ScenarioDAO()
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
            serviceChiffrement = new ServiceChiffrement();
        }

        public async Task<IEnumerable<Scenario>> RecupererTousScenarios()
        {
            List<Scenario> scenarios = new List<Scenario>();

            try
            {
                // Construire l'URL de l'API
                string adresse = String.Format(Constants.API_URL + "/ChatBot/RecupererTousScenarios");

                // Envoyer une requête GET à l'API
                HttpResponseMessage responseHttp = await client.GetAsync(adresse);
                responseHttp.EnsureSuccessStatusCode(); // Lève une exception si le statut n'est pas un succès

                // Lire la réponse en tant que chaîne JSON
                string response = await responseHttp.Content.ReadAsStringAsync();

                // Désérialiser la réponse JSON en une liste de scénarios
                scenarios = System.Text.Json.JsonSerializer.Deserialize<List<Scenario>>(response);
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de la récupération de tous les scénarios : " + ex.Message);
            }

            return scenarios;
        }

    }
}
