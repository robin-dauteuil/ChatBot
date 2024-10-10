using Client.Model;
using Client.VueModel;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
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
            String adresseEnvoie = String.Format("https://localhost:7277/ProspectControlleur/AjouterProspect");
            HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresseEnvoie, prospect);
        }

        public async Task ModifierProspect(Prospect prospect)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Prospect>?> RécupererTousProspects()
        {
            throw new NotImplementedException();
        }



        public async Task SupprimerProspect(Prospect prospect)
        {
            String adresseEnvoie = String.Format("https://localhost:7093/Invite/DeleteInvite?id={0}", prospect.idProspect);
            HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);
        }

        
    }
}
