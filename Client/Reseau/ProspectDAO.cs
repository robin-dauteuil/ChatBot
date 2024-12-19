using Client.Exceptions;
using Client.VueModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Security.Cryptography;
using Client.Services;
using Client.Model.Prospectss;



namespace Client.Reseau
{
    /// <summary>
    /// Classe pour gérer les opérations réseau liées aux prospects.
    /// </summary>
    public class ProspectDAO : ClientDAO, IProspectDAO
    {

        /// <summary>
        /// Client http
        /// </summary>
        private HttpClient client;

        private ServiceChiffrement serviceChiffrement;

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public ProspectDAO()
        {
            
            this.client = new HttpClient();
            serviceChiffrement = new ServiceChiffrement();
        }


        /// <summary>
        /// Ajoute un prospect sur le serveur.
        /// </summary>
        /// <param name="prospect">prospect à ajouter</param>
        /// <returns>vrai si a réussi</returns>
        /// <exception cref="ExceptionReseau"></exception>
        public async Task<ApiReponse> AjouterProspect(Prospect? prospect)
        {
            ApiReponse apiReponse = new ApiReponse();

            try
            {
                String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/AjouterProspect");
                HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresseEnvoie, prospect);

                // Lire l'ApiReponse depuis la réponse HTTP
                apiReponse = await reponseHttp.Content.ReadFromJsonAsync<ApiReponse>();

            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de l'ajout du prospect : " + ex.Message);
            }

            return apiReponse;
        }


        /// <summary>
        /// Modifie un prospect existant sur le serveur.
        /// </summary>
        /// <param name="prospect">prospect à modifier</param>
        /// <returns>ApiReponse contenant le code et message de réussite ou d'erreur</returns>
        public async Task<ApiReponse> ModifierProspect(Prospect prospect)
        {
            ApiReponse apiReponse = new ApiReponse();

            try
            {
                string adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/ModifierProspect");
                HttpResponseMessage reponseHttp = await client.PutAsJsonAsync(adresseEnvoie, prospect);
                reponseHttp.EnsureSuccessStatusCode();

                apiReponse = await reponseHttp.Content.ReadFromJsonAsync<ApiReponse>();
            }
            catch (Exception ex)
            {
                apiReponse.Success = 1;
                apiReponse.Message = "Erreur lors de la modification du prospect : " + ex.Message;
            }

            return apiReponse;
        }



        /// <summary>
        /// Récupère les sources associées à un prospect par son identifiant.
        /// </summary>
        /// <param name="id">id du prospect</param>
        /// <returns>sa liste de source</returns>
        /// <exception cref="ExceptionReseau"></exception>
        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> sources = new List<string>();

            // Use the shared HttpClient (this.client) with SSL configuration
            try
            {
                string apiUrl = Constants.API_URL + $"/ProspectControlleur/RecupererSourcesDeProspect?id={id}";

                HttpResponseMessage response = await this.client.GetAsync(apiUrl); // Use this.client
                response.EnsureSuccessStatusCode();

                sources = await response.Content.ReadFromJsonAsync<List<string>>();

            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de la récupération des sources du prospect : " + ex.Message);
            }

            return sources;
        }



        /// <summary>
        /// Récupère tous les prospects du serveur.
        /// </summary>
        /// <returns>Liste de prospects</returns>
        /// <exception cref="ExceptionReseau"></exception>
        public async Task<IEnumerable<Prospect>?> RecupererTousProspects()
        {
            List<Prospect> prospects = new List<Prospect>();

            try
            {
                string adresse = String.Format(Constants.API_URL + "/ProspectControlleur/RecupererTousProspects");

                HttpResponseMessage responseHttp = await client.GetAsync(adresse).ConfigureAwait(false);
                responseHttp.EnsureSuccessStatusCode();

                string response = await responseHttp.Content.ReadAsStringAsync();

                prospects = JsonSerializer.Deserialize<List<Prospect>>(response);
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de la récupération de tous les prospects : " + ex.Message);
            }

            return prospects;
        }


        /// <summary>
        /// supprime un prospect
        /// </summary>
        /// <param name="prospect"></param>
        /// <returns></returns>
        /// <exception cref="ExceptionReseau"></exception>
        public async Task<bool> SupprimerProspect(Prospect prospect)
        {
            bool result = false;

            try
            {           
                String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/SupprimerProspect?id={0}", prospect.idProspect);
                HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);

                reponseHttp.EnsureSuccessStatusCode();
                result = reponseHttp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de la suppression du prospect : " + ex.Message);
            }

            return result;
        }

        /// <summary>
        /// Envoie une liste de prospects au serveur pour importation.
        /// </summary>
        /// <param name="prospects">La liste des prospects à importer.</param>
        /// <returns>Un booléen indiquant si l'importation a réussi.</returns>
        /// <exception cref="ExceptionReseau">
        /// Lancée si une erreur réseau ou une autre exception survient lors de la communication avec le serveur.
        /// </exception>
        public async Task<ApiReponse> ImporterProspects(List<Prospect> prospects)
        {
            ApiReponse apiReponse = new ApiReponse();

            try
            {
                string adresseEnvoie = $"{Constants.API_URL}/ProspectControlleur/ImporterProspects";
                HttpResponseMessage reponse = await client.PostAsJsonAsync(adresseEnvoie, prospects);

                apiReponse = await reponse.Content.ReadFromJsonAsync<ApiReponse>();
                
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de l'importation des prospects : " + ex.Message);
            }

            return apiReponse;
        }

        public async Task<ApiReponse> AjouterListeNoireProspect(int id)
        {
            ApiReponse result = new ApiReponse();

            try
            {
                string adresseEnvoie = $"{Constants.API_URL}/ProspectControlleur/AjouterListeNoireProspect?id={id}";

                HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);
                reponseHttp.EnsureSuccessStatusCode();

                result = await reponseHttp.Content.ReadFromJsonAsync<ApiReponse>();
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de l'ajout du prospect à la liste noire : " + ex.Message);
            }

            return result;
        }

        public async Task<ApiReponse> RetirerListeNoireProspect(string numTel)
        {
            bool result = false;

            try
            {
                string adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/RetirerListeNoireProspect?numTel={0}", numTel);
                HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);

                reponseHttp.EnsureSuccessStatusCode();
                result = reponseHttp.IsSuccessStatusCode;
                return await reponseHttp.Content.ReadFromJsonAsync<ApiReponse>();


            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors du retrait du prospect de la liste noire : " + ex.Message);
            }
        }

        public async Task<List<string>> RecupererToutesSources()
        {
            List<string> sources = new List<string>();

            try
            {
                string apiUrl = Constants.API_URL + $"/ProspectControlleur/RecupererToutesSources";
                HttpResponseMessage response = await this.client.GetAsync(apiUrl);

                // Vérifier le code de statut de la réponse
                if (response.IsSuccessStatusCode)
                {
                    // Désérialiser la réponse en ApiReponse
                    var apiReponse = await response.Content.ReadFromJsonAsync<ApiReponse<List<string>>>();

                    sources = apiReponse.Data;
                }
                else
                {
                    // Les erreurs HTTP (4xx et 5xx)
                    string errorMessage = $"Erreur HTTP : {response.StatusCode} - {response.ReasonPhrase}";

                    try
                    {
                        var errorResponse = await response.Content.ReadFromJsonAsync<ApiReponse>();
                        if (errorResponse != null && errorResponse.Message != null)
                        {
                            errorMessage = errorResponse.Message;
                        }
                    }
                    catch (Exception) { } // Ignorer les erreurs de désérialisation du message d'erreur

                    throw new ExceptionReseau(errorMessage);
                }
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de la récupération des sources : " + ex.Message);
            }

            return sources;
        }

        public async Task<bool> SupprimerListProspects(List<Prospect> prospects)
        {
            bool result = false;

            try
            {
                // Extraire les IDs des prospects
                var ids = prospects.Select(p => p.idProspect).ToList();
                // Envoyer la liste d'ID dans le corps de la requ�te en POST
                String adresseEnvoie = Constants.API_URL + "/ProspectControlleur/SupprimerProspect";

                HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresseEnvoie, ids);
                reponseHttp.EnsureSuccessStatusCode();
                result = reponseHttp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de la suppression de la liste de prospects : " + ex.Message);
            }

            return result;
        }
        
        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {
            bool result = false;

            try
            {
                String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/AjouterSourceProspect");


                HttpResponseMessage reponse = await client.PostAsJsonAsync(adresseEnvoie, prospect);
                reponse.EnsureSuccessStatusCode();

                if (reponse.IsSuccessStatusCode)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw new ExceptionReseau("Erreur lors de l'ajout de la source au prospect : " + ex.Message);
            }

            return result;
        }
    }
}
