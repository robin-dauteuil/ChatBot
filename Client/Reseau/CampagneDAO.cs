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
    /// <summary>
    /// Classe pour les DAO des campagnes, contient les méthodes pour les requêtes HTTP
    /// </summary>
    public class CampagneDAO : ClientDAO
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

            this.client = new HttpClient();
        }


    }
}
