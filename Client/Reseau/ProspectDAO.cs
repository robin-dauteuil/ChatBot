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

        public async Task ModifierProspect(Prospect prospect)
        {
            
            //uri.escapedatastring pour encoder les caractère speciaux pour la requete http
            string url = string.Format(
                Constants.API_URL + "/ProspectControlleur/ModifierProspect?id={0}&nom={1}&prenom={2}&telephone={3}&dateImport={4}&estBloque={5}&idStatus={6}&sources={7}",
                prospect.idProspect,
                Uri.EscapeDataString(prospect.nom),
                Uri.EscapeDataString(prospect.prenom),
                Uri.EscapeDataString(prospect.telephone),
                prospect.dateImport.ToString("dd-MM-yyyy"),
                prospect.estBloque,
                prospect.statut,
                prospect.sources
            );

            HttpResponseMessage reponse = await client.PutAsync(url, null);
            reponse.EnsureSuccessStatusCode();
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
