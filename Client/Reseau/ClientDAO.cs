using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Client.Reseau
{
    /// <summary>
    /// Classe abstraite pour les DAO des clients, contient les méthodes pour initialiser le client HTTP
    /// </summary>
    public abstract class ClientDAO
    {

        private string emprienteConnue = "B1ECCA8AA49E72D3A05376DA5B8700B1F9A5B72C";
        /// <summary>
        /// Initialise le client HTTP pour la mise en production
        /// </summary>
        /// <returns>le client HTTP</returns>
        protected HttpClient InitialiseClient()
        {
            
            HttpClientHandler handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                {
                    // Validate the server certificate fingerprint
                    if (cert.GetCertHashString() != emprienteConnue)
                    {
                        throw new InvalidOperationException("Certificat non valide ou inconnu.");
                    }
                    return true;
                }
            };
            
            return new HttpClient(handler);
        }
    }
}
