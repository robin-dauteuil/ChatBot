using Client.ChatBotProj.Model;
using Client.Exceptions;
using Client.Services;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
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

        /// <summary>
        /// Déclenche une campagne en utilisant un scénario et une liste de prospects.
        /// </summary>
        /// <param name="scenario">Le scénario utilisé pour la campagne.</param>
        /// <param name="prospects">La liste des prospects à contacter.</param>
        /// <returns>Un booléen indiquant si la campagne a été déclenchée avec succès.</returns>
        public async Task<bool> DeclencherCampagne(Campagne campagne)
        {

            bool result = false;
            try
            {
                // URL de l'API
                string adresse = String.Format(Constants.API_URL +"/ChatBot/DeclencherCampagne");

                // Afficher les données pour déboguer
                string json = System.Text.Json.JsonSerializer.Serialize(campagne);

                // Effectuer la requête POST
                HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresse, campagne);

                // Vérifier le statut de la réponse
                reponseHttp.EnsureSuccessStatusCode();
                result =  reponseHttp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception lors du déclenchement de la campagne : {ex.Message}");
                
            }

            return result;
        }


    }
}
