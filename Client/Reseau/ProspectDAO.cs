using Client.Model;
using Client.VueModel;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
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

        
    }
}
