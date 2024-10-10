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
            throw new NotImplementedException();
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

        public async Task<IEnumerable<Prospect>?> RécupererTousProspects()
        {
            throw new NotImplementedException();
        }



        public async Task SupprimerProspect(Prospect prospect)
        {
            String adresseEnvoie = String.Format(Constants.API_URL + "/Invite/DeleteInvite?id={0}", prospect.idProspect);
            HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);
        }

        
    }
}
