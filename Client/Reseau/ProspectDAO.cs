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
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        public async Task<bool> ModifierProspect(Prospect prospect)
        {
            string url = string.Format(
                Constants.API_URL + "/ProspectControlleur/ModifierProspect",
                prospect.idProspect,
                Uri.EscapeDataString(prospect.nom),
                Uri.EscapeDataString(prospect.prenom),
                Uri.EscapeDataString(prospect.telephone),
                prospect.dateImport.ToString("yyyy-MM-dd"), // Format ISO 8601 (conventionnel)
                prospect.estBloque,
                prospect.statut
            );

            StringContent content = new StringContent(JsonSerializer.Serialize(prospect), Encoding.UTF8, "application/json");
            string contentstring = await content.ReadAsStringAsync();

            HttpResponseMessage reponse = await client.PutAsync(url, content);

            reponse.EnsureSuccessStatusCode();
            return reponse.IsSuccessStatusCode;
        }

        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> sources = new List<string>();

            using (HttpClient client = new HttpClient())
            {
                
                string apiUrl =  Constants.API_URL +  $"/ProspectControlleur/RecupererSourcesDeProspect?id={id}";

                HttpResponseMessage response = await client.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode(); 

                sources = await response.Content.ReadFromJsonAsync<List<string>>();
                
                
            }

            return sources;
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

        public async Task<IEnumerable<Prospect>?> RecupererTousProspects()
        {
            string adresse = String.Format(Constants.API_URL + "/ProspectControlleur/RecupererTousProspects");

            HttpResponseMessage responseHttp = await client.GetAsync(adresse);
            string response = await responseHttp.Content.ReadAsStringAsync();
            List<Prospect> prospects = System.Text.Json.JsonSerializer.Deserialize<List<Prospect>>(response);

            return prospects;
        }



        public async Task SupprimerProspect(List<Prospect> listeProspect)
        {

            // Extraire les IDs des prospects
            var ids = listeProspect.Select(p => p.idProspect).ToList();
            // Envoyer la liste d'ID dans le corps de la requête en POST
            String adresseEnvoie = Constants.API_URL + "/ProspectControlleur/SupprimerProspect";

            HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresseEnvoie, ids);
        }


        /// <summary>
        /// ajoute un invité
        /// </summary>
        /// <param name="invite">l'invité à ajouter</param>
        /// <returns></returns>
        public async Task<bool> ImporterProspects(List<Prospect> prospects)
        {
            bool result = false;
            String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/ImporterProspects");
            HttpResponseMessage reponse = await client.PostAsJsonAsync(adresseEnvoie, prospects);
            // Vérification de la réponse
            if (reponse.IsSuccessStatusCode)
            {
                // Si le statut HTTP est 200 OK ou similaire, l'insertion a réussi
                result = true;
            }

            return result ;


        }

    }
}
