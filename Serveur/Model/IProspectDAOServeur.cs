using Model;
using System.ComponentModel;

namespace Serveur.Model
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

        public Task<bool> AjouterListeNoireProspect(int id);

        public Task<bool> RetirerListeNoireProspect(int id);

        public Task<bool> SupprimerListProspects(List<int> ids);

        public Task<bool> AjouterSourceProspect(Prospect prospect);
    }
}
