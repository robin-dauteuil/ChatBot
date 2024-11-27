using Client.VueModel.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Prospectss.FiltreProspect
{
    /// <summary>
    /// La classe FiltreurProspect implémente l'interface IFiltreurProspect et fournit des méthodes pour filtrer et rechercher des prospects.
    /// </summary>
    public class FiltreurProspect : IFiltreurProspect
    {
        /// <summary>
        /// Filtre une liste de prospects en fonction des critères spécifiés dans l'objet FiltresProspects.
        /// </summary>
        /// <param name="prospects">La liste des prospects à filtrer.</param>
        /// <param name="filtres">Les critères de filtrage à appliquer (sources, date d'import, statut liste noire).</param>
        /// <returns>Une liste de prospects filtrés basée sur les critères fournis.</returns>
        public async Task<List<ProspectVM>> Filtrer(List<ProspectVM> prospects, FiltresProspects filtres)
        {
            // Utiliser LINQ pour appliquer les filtres
            var query = prospects.AsQueryable();

            // Filtrer par sources si la liste n'est pas vide
            if (filtres.sourcesFiltrees != null && filtres.sourcesFiltrees.Count > 0)
            {
                query = query.Where(p => p.sources.Any(source => filtres.sourcesFiltrees.Contains(source)));
            }

            // Filtrer par intervalle de temps si les dates sont spécifiées
            if (filtres.dateDebut.HasValue)
            {
                query = query.Where(p => p.dateImport >= filtres.dateDebut.Value);
            }

            if (filtres.dateFin.HasValue)
            {
                query = query.Where(p => p.dateImport <= filtres.dateFin.Value);
            }

            // Filtrer par statut de liste noire
            if (filtres.voirListeNoire && !filtres.voirSansListeNoire)
            {
                query = query.Where(p => p.model.statut == Statut.LISTE_NOIRE);
            }

            if (filtres.voirSansListeNoire && !filtres.voirListeNoire)
            {
                query = query.Where(p => p.model.statut != Statut.LISTE_NOIRE);
            }

            // Retourner la liste filtrée sous forme asynchrone
            return await Task.FromResult(query.ToList());
        }

        /// <summary>
        /// Effectue une recherche parmi les prospects en fonction d'une chaîne de recherche.
        /// La recherche est effectuée sur les noms et prénoms des prospects, et elle est insensible à la casse.
        /// </summary>
        /// <param name="prospects">La liste des prospects dans laquelle effectuer la recherche.</param>
        /// <param name="recherche">La chaîne de recherche utilisée pour filtrer les prospects.</param>
        /// <returns>Une liste de prospects correspondant à la recherche.</returns>
        public async Task<List<ProspectVM>> Rechercher(List<ProspectVM> prospects, string recherche)
        {
            // Diviser la chaîne de recherche par les espaces pour obtenir chaque partie
            string[] termesRecherche = recherche.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Utiliser LINQ pour filtrer la liste en fonction des termes de recherche
            var resultats = await Task.Run(() =>
            {
                return prospects.Where(p =>
                    termesRecherche.All(term =>
                        p.nom.StartsWith(term, StringComparison.OrdinalIgnoreCase) ||
                        p.prenom.StartsWith(term, StringComparison.OrdinalIgnoreCase) ||
                        p.telephone.StartsWith(term, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            });

            return resultats; // Retourne la liste des résultats filtrés.
        }
    }
}
