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
        /// Ajoute un nouveau prospect.
        /// </summary>
        /// <param name="prospect">Objet Prospect à ajouter</param>
        /// <returns>Tâche asynchrone</returns>
        Task AjouterProspect(Prospect? prospect);

        /// <summary>
        /// Modifie un prospect existant.
        /// </summary>
        /// <param name="prospect">Objet Prospect à modifier</param>
        /// <returns>Tâche asynchrone</returns>
        Task<bool> ModifierProspect(Prospect prospect);

        /// <summary>
        /// Récupère tous les prospects.
        /// </summary>
        /// <returns>Une tâche retournant une liste de prospects.</returns>
        Task<IEnumerable<Prospect>?> RecupererTousProspects();

        /// <summary>
        /// Supprime un prospect.
        /// </summary>
        /// <param name="prospect">Objet Prospect à supprimer</param>
        /// <returns>Tâche asynchrone</returns>
        Task<bool> SupprimerProspect(Prospect prospect);


        /// <summary>
        /// Récupère les sources d'un prospect.
        /// </summary>
        /// <param name="id">Id du prospect</param>
        /// <returns></returns>
        Task<List<string>> RecupererSourcesDeProspect(int id);



        Task<bool> ImporterProspects(List<Prospect> prospects);

        Task<bool> AjouterListeNoireProspect(int id);

        Task<bool> RetirerListeNoireProspect(int id);

        Task<List<string>> RecupererToutesSources();

        Task<bool> SupprimerListProspects(List<Prospect> prospects);

        Task<bool> AjouterSourceProspect(Prospect prospect);
    }
}
