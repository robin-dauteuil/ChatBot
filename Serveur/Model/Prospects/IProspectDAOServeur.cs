using Serveur.Data;
using System.ComponentModel;

namespace Serveur.Model.Prospects
{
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
        public Task<bool> ModifierProspect(Prospect? prospect);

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


        public Task<bool> ImporterProspects(List<Prospect> prospects);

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

        public Task<bool> SupprimerListProspects(List<int> ids);

        public Task<bool> AjouterSourceProspect(Prospect prospect);


        Task<Prospect> RecupererProspectParEmail(string email);
    }
}
