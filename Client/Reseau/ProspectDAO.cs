using Client.Model;
using Client.VueModel;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Client.Reseau
{
    public class ProspectDAO : IProspectDAO
    {

        /// <summary>
        /// Client http
        /// </summary>
        private HttpClient client = new HttpClient();

        public async Task AjouterProspect(Prospect? prospect)
        {
            String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/AjouterProspect");
            HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresseEnvoie, prospect);
        }

        /// <summary>
        /// Modifie un prospect existant sur le serveur.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifi�es.</param>
        public async Task<bool> ModifierProspect(Prospect prospect)
        {
            string url = string.Format(Constants.API_URL + "/ProspectControlleur/ModifierProspect");

            var options = new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping 
            };

            StringContent content = new StringContent(JsonSerializer.Serialize(prospect, options), Encoding.UTF8, "application/json");
            string contentstring = await content.ReadAsStringAsync();

            HttpResponseMessage reponse = await client.PutAsync(url, content);

            return reponse.IsSuccessStatusCode;
        }

        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> sources = new List<string>();

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string apiUrl =  Constants.API_URL +  $"/ProspectControlleur/RecupererSourcesDeProspect?id={id}";

                    HttpResponseMessage response = await client.GetAsync(apiUrl);
                    response.EnsureSuccessStatusCode(); 

                    sources = await response.Content.ReadFromJsonAsync<List<string>>();
                }
                catch (Exception ex)
                {

                }
            }

            return sources;
        }

        public async Task<IEnumerable<Prospect>?> RecupererTousProspects()
        {
            string adresse = String.Format(Constants.API_URL + "/ProspectControlleur/RecupererTousProspects");

            HttpResponseMessage responseHttp = await client.GetAsync(adresse);
            string response = await responseHttp.Content.ReadAsStringAsync();
            List<Prospect> prospects = System.Text.Json.JsonSerializer.Deserialize<List<Prospect>>(response);

            return prospects;
        }



        public async Task<bool> SupprimerProspect(Prospect prospect)
        {
            String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/SupprimerProspect?id={0}", prospect.idProspect);
            HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);
            return reponseHttp.IsSuccessStatusCode;
        }


        /// <summary>
        /// ajoute un invit�
        /// </summary>
        /// <param name="invite">l'invit� � ajouter</param>
        /// <returns></returns>
        public async Task<bool> ImporterProspects(List<Prospect> prospects)
        {
            bool result = false;
            String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/ImporterProspects");
            HttpResponseMessage reponse = await client.PostAsJsonAsync(adresseEnvoie, prospects);
            // V�rification de la r�ponse
            if (reponse.IsSuccessStatusCode)
            {
                // Si le statut HTTP est 200 OK ou similaire, l'insertion a r�ussi
                result = true;
            }
            return result;
        }


        public async Task<bool> AjouterListeNoireProspect(int id)
        {
            string adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/AjouterListeNoireProspect?id={0}", id);
            HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);
            return reponseHttp.IsSuccessStatusCode;
        }

        public async Task<bool> RetirerListeNoireProspect(int id)
        {
            string adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/RetirerListeNoireProspect?id={0}", id);
            HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);
            return reponseHttp.IsSuccessStatusCode;

        }

        public async Task<List<string>> RecupererToutesSources()
        {
            List<string> sources = new List<string>();

            using (HttpClient client = new HttpClient())
            {

                string apiUrl = Constants.API_URL + $"/ProspectControlleur/RecupererToutesSources";

                HttpResponseMessage response = await client.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();

                sources = await response.Content.ReadFromJsonAsync<List<string>>();

            }

            return sources;
        }

        public async Task<bool> SupprimerListProspects(List<Prospect> prospects)
        {
            // Extraire les IDs des prospects
            var ids = prospects.Select(p => p.idProspect).ToList();
            // Envoyer la liste d'ID dans le corps de la requ�te en POST
            String adresseEnvoie = Constants.API_URL + "/ProspectControlleur/SupprimerProspect";

            HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresseEnvoie, ids);
            return reponseHttp.IsSuccessStatusCode;
        }

        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {
            bool result = false;
            String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/AjouterSourceProspect");

 
            HttpResponseMessage reponse = await client.PostAsJsonAsync(adresseEnvoie, prospect);

            if (reponse.IsSuccessStatusCode)
            {
                result = true;
            }

            return result;
        }
    }
}
