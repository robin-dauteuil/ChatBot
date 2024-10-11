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
            String adresseEnvoie = String.Format("https://localhost:7277/ProspectControlleur/AjouterProspect");
            HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresseEnvoie, prospect);
        }

        public async Task ModifierProspect(Prospect prospect)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Prospect>?> RecupererTousProspects()
        {
            string adresse = String.Format("https://localhost:7277/ProspectControlleur/RecupererTousProspects");

            HttpResponseMessage responseHttp = await client.GetAsync(adresse);
            string response = await responseHttp.Content.ReadAsStringAsync();
            List<Prospect> prospects = System.Text.Json.JsonSerializer.Deserialize<List<Prospect>>(response);

            return prospects;
        }



        public async Task SupprimerProspect(Prospect prospect)
        {
            String adresseEnvoie = String.Format("https://localhost:7093/Invite/DeleteInvite?id={0}", prospect.idProspect);
            HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);
        }


        /// <summary>
        /// ajoute un invité
        /// </summary>
        /// <param name="invite">l'invité à ajouter</param>
        /// <returns></returns>
        public async Task<bool> ImporterProspects(List<Prospect> prospects)
        {
            bool result = false;
            String adresseEnvoie = String.Format("https://localhost:7277/ProspectControlleur/ImporterProspects");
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
