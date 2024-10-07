using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model
{
    public interface IProspectDAO
    {
        /// <summary>
        /// Renvoie la liste de tous les invités
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Prospect> RécupererTousProspects();

        /// <summary>
        /// Modifie un invité
        /// </summary>
        /// <param name="invite">invité modifié</param>
        /// <returns></returns>
        public bool ModifierProspect(Prospect prospect);

        /// <summary>
        /// Supprime un invité
        /// </summary>
        /// <param name="id">id de l'invité à supprimer</param>
        /// <returns></returns>
        public bool SupprimerProspect(int id);

        /// <summary>
        /// Ajout d'un invité
        /// </summary>
        /// <param name="invite">invité à ajouter</param>
        /// <returns></returns>
        public bool AjouterProspect(Prospect? prospect);
    }
}
