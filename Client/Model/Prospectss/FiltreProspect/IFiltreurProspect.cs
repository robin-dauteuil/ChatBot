using Client.VueModel.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Prospectss.FiltreProspect
{
    /// <summary>
    /// Interface IFiltreurProspect définissant les méthodes pour filtrer et rechercher des prospects.
    /// </summary>
    public interface IFiltreurProspect
    {
        /// <summary>
        /// Filtre une liste de prospects en fonction des critères spécifiés.
        /// </summary>
        /// <param name="prospects">La liste des prospects à filtrer.</param>
        /// <param name="filtres">Les critères de filtrage appliqués aux prospects (nom, prénom, source, etc.).</param>
        /// <returns>Une liste des prospects filtrés.</returns>
        Task<List<ProspectVM>> Filtrer(List<ProspectVM> prospects, FiltresProspects filtres);

        /// <summary>
        /// Effectue une recherche parmi les prospects en fonction d'une chaîne de recherche.
        /// </summary>
        /// <param name="prospects">La liste des prospects sur laquelle la recherche est effectuée.</param>
        /// <param name="recherche">La chaîne de recherche, utilisée pour filtrer les prospects en fonction du nom ou du prénom.</param>
        /// <returns>Une liste des prospects correspondant à la recherche.</returns>
        Task<List<ProspectVM>> Rechercher(List<ProspectVM> prospects, string recherche);
    }
}
