using Serveur.Data;
using System.ComponentModel;

namespace Serveur.Model.Prospects
{
        /// <summary>
        /// Interface pour la gestion des prospects dans la base de données côté serveur.
        /// Fournit des méthodes pour récupérer, modifier, supprimer, ajouter, et gérer les prospects,
        /// ainsi que pour gérer la liste noire et les sources associées.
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
                /// Supprime un invité
                /// </summary>
                /// <param name="id">id de l'invité à supprimer</param>
                /// <returns></returns>
                public Task<bool> SupprimerProspect(int id);

                /// <summary>
                /// Ajout d'un invité
                /// </summary>
                /// <param name="invite">invité à ajouter</param>
                /// <returns></returns>
                public Task<bool> AjouterProspect(Prospect? prospect);

                /// <summary>
                /// Importe une liste de prospects dans la base de données.
                /// </summary>
                /// <param name="prospects">La liste des prospects à importer.</param>
                /// <returns>True si l'importation a réussi, False sinon.</returns>
                public Task<ApiReponse> ImporterProspectsCSV(List<Prospect> prospects);

                /// <summary>
                /// Ajoute de la liste noire (données hashé et chiffrer) un prospect
                /// </summary>
                /// <param name="id">id du prospect a mettre sous liste noire</param>
                /// <returns>Si cela à fonctionner ou pas en bool</returns>
                public Task<ApiReponse> AjouterListeNoireProspect(int id);

                /// <summary>
                /// Enlève de la liste noire (données hashé et chiffrer) un prospect
                /// </summary>
                /// <param name="numTel">son numéro de téléphone comme clé de chiffrement</param>
                /// <returns>Si cela à fonctionner ou pas en bool</returns>
                public Task<ApiReponse> RetirerListeNoireProspect(string numTel);

                /// <summary>
                /// Supprime une liste de prospects en fonction de leurs IDs.
                /// </summary>
                /// <param name="ids">Liste des IDs des prospects à supprimer.</param>
                /// <returns>True si la suppression a réussi, False sinon.</returns>
                public Task<bool> SupprimerListProspects(List<int> ids);

                /// <summary>
                /// Ajoute une source à un prospect.
                /// </summary>
                /// <param name="prospect">Le prospect auquel ajouter la source.</param>
                /// <returns>True si l'ajout a réussi, False sinon.</returns>
                public Task<bool> AjouterSourceProspect(Prospect prospect);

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
        }
}
