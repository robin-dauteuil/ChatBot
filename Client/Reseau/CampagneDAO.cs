using Client.Model.Campagness;
using Client.Model.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Client.Reseau
{
    public class CampagneDAO : ICampagneDAO
    {
        /// <summary>
        /// Client http
        /// </summary>
        private HttpClient client;

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public CampagneDAO()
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


    }
}
