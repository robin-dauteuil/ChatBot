using MySqlConnector;
using Serveur.Data;

namespace Serveur.Model.Prospects

{
        /// <summary>
        /// Interface pour la gestion des sources associées aux prospects dans la base de données.
        /// Fournit des méthodes pour récupérer, insérer, et gérer les sources des prospects.
        /// </summary>
        public interface ISourceDAO
        {
                /// <summary>
                /// Récupère toutes les sources disponibles dans la base de données.
                /// </summary>
                /// <returns>Une ApiReponse contenant le nom de toutes les sources.</returns>
                public Task<ApiReponse<List<string>>> RécupererToutesSources();

                /// <summary>
                /// Insère une nouvelle source dans la base de données si elle n'existe pas déjà.
                /// </summary>
                /// <param name="nomSource">Le nom de la source à insérer.</param>
                /// <returns>L'ID de la source insérée ou existante.</returns>
                public Task<int> InsererSourceSiInexistante(string nomSource);

                /// <summary>
                /// Récupère toutes les sources associées à un prospect spécifique.
                /// </summary>
                /// <param name="id">L'identifiant du prospect.</param>
                /// <returns>Une liste contenant les noms des sources associées au prospect.</returns>
                public Task<List<string>> RecupererSourcesDeProspect(int id);


                /// <summary>
                /// Méthode pour ajouter les sources à un prospect.
                /// </summary>
                /// <param name="prospect">Le prospect auquel les sources doivent être ajoutées.</param>
                /// <returns>True si l'ajout a réussi, sinon False.</returns>
                public Task<bool> AjouterSourceProspect(Prospect prospect);




        }
}
