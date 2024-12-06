using Client.Exceptions;
using Client.Model.Campagness;
using Client.Model.Scenarioss;
using Client.Reseau.DTO;
using Client.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace Client.Reseau
{
    internal class ScenarioDAO : IScenarioDAO
    {
        /// <summary>
        /// Client HTTP
        /// </summary>
        private readonly HttpClient client;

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
        }

        /// <summary>
        /// Récupère tous les scénarios.
        /// </summary>
        /// <returns>Liste de tous les scénarios disponibles.</returns>
        public async Task<IEnumerable<Scenario>> RecupererTousScenarios()
        {
            List<Scenario> scenarios = new List<Scenario>();

            try
            {
                // Construire l'URL de l'API
                string adresse = $"{Constants.API_URL}/ScenarioControlleur/RecupererTousScenarios";

                // Envoyer une requête GET à l'API
                HttpResponseMessage responseHttp = await client.GetAsync(adresse);
                responseHttp.EnsureSuccessStatusCode(); // Lève une exception si le statut n'est pas un succès

                // Lire la réponse en tant que chaîne JSON
                string response = await responseHttp.Content.ReadAsStringAsync();

                // Désérialiser la réponse JSON en une liste de scénarios
                scenarios = JsonSerializer.Deserialize<List<Scenario>>(response);
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de la récupération de tous les scénarios : " + ex.Message);
            }

            return scenarios;
        }

        /// <summary>
        /// Enregistre un scénario
        /// </summary>
        /// <param name="scenario">scénario à enregistrer</param>
        /// <returns></returns>
        public async Task<ApiReponse> EnregistrerScenario(Scenario scenario)
        {
            ApiReponse reponse = new ApiReponse();

            try
            {
                // URL de l'API
                string adresse = $"{Constants.API_URL}/ScenarioControlleur/EnregistrerScenario";

                // Effectuer la requête POST
                HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresse, scenario);

                // Vérifier le statut de la réponse
                reponseHttp.EnsureSuccessStatusCode();

                // Lire la réponse en tant que chaîne JSON
                reponse = await reponseHttp.Content.ReadFromJsonAsync<ApiReponse>();
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau($"Erreur lors de l'enregistrement du scénario : {ex.Message}");
            }

            return reponse;
        }

        /// <summary>
        /// Supprime un scénario de la base de données.
        /// </summary>
        /// <param name="idScenario"></param>
        /// <returns></returns>
        /// <exception cref="ExceptionReseau"></exception>
        public async Task<ApiReponse> SupprimerScenario(int idScenario)
        {
            ApiReponse reponse = new ApiReponse();

            try
            {
                // URL de l'API
                string adresse = $"{Constants.API_URL}/ScenarioControlleur/SupprimerScenario?id={idScenario}";

                // Effectuer la requête DELETE
                HttpResponseMessage reponseHttp = await client.GetAsync(adresse);

                // Vérifier le statut de la réponse
                reponseHttp.EnsureSuccessStatusCode();

                // Lire la réponse en tant que chaîne JSON
                reponse = await reponseHttp.Content.ReadFromJsonAsync<ApiReponse>();
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau($"Erreur lors de la suppression du scénario : {ex.Message}");
            }

            return reponse;
        }

        /// <summary>
        /// Vérifie si un scénario est référencé dans Conversations.
        /// </summary>
        /// <param name="idScenario"></param>
        /// <returns></returns>
        /// <exception cref="ExceptionReseau"></exception>
        public async Task<ApiReponse> VerifierQuestionsScenario(int idScenario)
        {
            ApiReponse reponse = new ApiReponse();

            try
            {
                // URL de l'API
                string adresse = $"{Constants.API_URL}/ScenarioControlleur/VerifierQuestionsScenario?id={idScenario}";

                // Effectuer la requête GET
                HttpResponseMessage reponseHttp = await client.GetAsync(adresse);

                // Vérifier le statut de la réponse
                reponseHttp.EnsureSuccessStatusCode();

                // Lire la réponse en tant que chaîne JSON
                reponse = await reponseHttp.Content.ReadFromJsonAsync<ApiReponse>();
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau($"Erreur lors de la vérification des questions du scénario : {ex.Message}");
            }

            return reponse;
        }

        /// <summary>
        /// Déclenche une campagne en utilisant un scénario et une liste de prospects.
        /// </summary>
        /// <param name="scenario">Le scénario utilisé pour la campagne.</param>
        /// <param name="prospects">La liste des prospects à contacter.</param>
        /// <returns>Un booléen indiquant si la campagne a été déclenchée avec succès.</returns>
        public async Task<bool> DeclencherCampagne(CampagneDTO campagneDTO)
        {
            bool result = false;

            try
            {
                // URL de l'API
                string adresse = $"{Constants.API_URL}/ChatBot/DeclencherCampagne";

                

                // Effectuer la requête POST
                HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresse, campagneDTO);

                // Vérifier le statut de la réponse
                reponseHttp.EnsureSuccessStatusCode();
                result = reponseHttp.IsSuccessStatusCode;

                if (result)
                {
                    Console.WriteLine("Campagne déclenchée avec succès.");
                }
                else
                {
                    Console.WriteLine($"Erreur lors du déclenchement de la campagne : {reponseHttp.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception lors du déclenchement de la campagne : {ex.Message}");
            }

            return result;
        }

        
    }
}
