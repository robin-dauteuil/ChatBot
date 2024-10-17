using Client.VueModel;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.FiltreProspect
{
    public class FiltreurProspect : IFiltreurProspect
    {

        public async Task<List<ProspectVM>> Filtrer(List<ProspectVM> prospects, FiltresProspects filtres)
        {

            // Utiliser LINQ pour appliquer les filtres 
            var query = prospects.AsQueryable();

            // Filtrer par nom si spécifié
            if (!string.IsNullOrEmpty(filtres.nom))
            {
                query = query.Where(p => p.nom.StartsWith(filtres.nom, StringComparison.OrdinalIgnoreCase));
            }

            // Filtrer par prénom si spécifié
            if (!string.IsNullOrEmpty(filtres.prenom))
            {
                query = query.Where(p => p.prenom.StartsWith(filtres.prenom, StringComparison.OrdinalIgnoreCase));
            }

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


        public async  Task<List<ProspectVM>> Rechercher(List<ProspectVM>prospects, string recherche)
        {
            // Diviser la chaîne de recherche par les espaces pour obtenir chaque partie
            string[] termesRecherche = recherche.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);


            var resultats = await Task.Run(() =>
            {
                return prospects.Where(p =>
                    termesRecherche.All(term =>
                        p.nom.StartsWith(term, StringComparison.OrdinalIgnoreCase) ||
                        p.prenom.StartsWith(term, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            });

            return resultats; // Retourne la liste des résultats filtrés.
        }

    }
}
