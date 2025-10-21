using Serveur.Data;
using System.ComponentModel;

namespace Serveur.Model.Prospects
{
        /// <summary>
        /// Interface pour la gestion des prospects dans la base de données côté serveur.
        /// Fournit des méthodes pour récupérer, modifier, ajouter et gérer les prospects,
        /// </summary>
        public interface IProspectDAOServeur
        {
                /// <summary>
                /// Renvoie la liste de tous les invités
                /// </summary>
                /// <returns></returns>
                public Task<IEnumerable<Prospect>> RécupererTousProspects();

                /// <summary>
                /// Modifie un invité
                /// </summary>
                /// <param name="invite">invité modifié</param>
                /// <returns></returns>
                public Task<ApiReponse> ModifierProspect(Prospect? prospect);

                

                /// <summary>
                /// Ajout d'un invité
                /// </summary>
                /// <param name="invite">invité à ajouter</param>
                /// <returns></returns>
                public Task<ApiReponse> AjouterProspect(Prospect? prospect);

                              
                /// <summary>
                /// Récupère un prospect en fonction de son adresse email.
                /// </summary>
                /// <param name="email">L'adresse email du prospect à rechercher.</param>
                /// <returns>Le prospect correspondant.</returns>
                Task<Prospect> RecupererProspectParEmail(string email);

                /// <summary>
                /// Met à jour le statut d'un prospect.
                /// </summary>
                /// <param name="prospect">prospect à mettre à jour</param>
                Task MettreAJourStatutProspect(Prospect prospect);

                /// <summary>
                /// Récupère un prospect en utilisant son identifiant unique.
                /// </summary>
                /// <param name="id">identifiant</param>
                /// <returns>prospect</returns>
                Task<Prospect> RecupererProspectParId(int id);
        }
}
