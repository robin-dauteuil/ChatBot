using Client.Exceptions;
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
using System.Windows;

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
            try
            {
                String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/AjouterProspect");
                HttpResponseMessage reponseHttp = await client.PostAsJsonAsync(adresseEnvoie, prospect);
                reponseHttp.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur réseau lors de l'ajout du prospect : " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                throw new ExceptionReseau("Erreur lors de l'ajout du prospect : " + ex.Message);
            }
        }

        /// <summary>
        /// Modifie un prospect existant sur le serveur.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        public async Task<bool> ModifierProspect(Prospect prospect)
        {
            try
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
            catch (Exception ex)
            {
                MessageBox.Show("Erreur réseau lors de la modification du prospect : " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                throw new ExceptionReseau("Erreur lors de la modification du prospect : " + ex.Message);
            }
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
                    MessageBox.Show("Erreur réseau lors de la récupération des sources du prospect : " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    throw new ExceptionReseau("Erreur lors de la récupération des sources du prospect : " + ex.Message);
                }
            }

            return sources;
        }

        public async Task<IEnumerable<Prospect>?> RecupererTousProspects()
        {
            try
            {
                string adresse = String.Format(Constants.API_URL + "/ProspectControlleur/RecupererTousProspects");

                HttpResponseMessage responseHttp = await client.GetAsync(adresse);
                responseHttp.EnsureSuccessStatusCode();

                string response = await responseHttp.Content.ReadAsStringAsync();

                List<Prospect> prospects = System.Text.Json.JsonSerializer.Deserialize<List<Prospect>>(response);

                return prospects;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur réseau lors de la récupération de tous les prospects : " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                throw new ExceptionReseau("Erreur lors de la récupération de tous les prospects : " + ex.Message);
            }
        }



        public async Task SupprimerProspect(Prospect prospect)
        {
            try
            {
                String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/SupprimerProspect?id={0}", prospect.idProspect);
                HttpResponseMessage reponseHttp = await client.GetAsync(adresseEnvoie);
                reponseHttp.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur réseau lors de la suppression du prospect : " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                throw new ExceptionReseau("Erreur lors de la suppression du prospect : " + ex.Message);
            }
        }


        /// <summary>
        /// ajoute un invité
        /// </summary>
        /// <param name="invite">l'invité à ajouter</param>
        /// <returns></returns>
        public async Task<bool> ImporterProspects(List<Prospect> prospects)
        {
            try
            {
                bool result = false;
                String adresseEnvoie = String.Format(Constants.API_URL + "/ProspectControlleur/ImporterProspects");
                HttpResponseMessage reponse = await client.PostAsJsonAsync(adresseEnvoie, prospects);
                
                // Vérification de la réponse
                reponse.EnsureSuccessStatusCode();
                return reponse.IsSuccessStatusCode;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur réseau lors de l'importation des prospects par CSV : " + ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                throw new ExceptionReseau("Erreur lors de l'importation des prospects par CSV : " + ex.Message);
            }

        }

    }
}
