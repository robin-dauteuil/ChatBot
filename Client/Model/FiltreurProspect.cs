using Client.VueModel;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model
{
    public class FiltreurProspect
    {

        public List<ProspectVM> Filtrer(List<ProspectVM> prospects, string nom = "", string prenom = "", List<string> sourcesFiltrees = null)
        {

            // Utiliser LINQ pour appliquer les filtres optionnels
            var query = prospects.AsQueryable();

            // Filtrer par nom si spécifié
            if (!string.IsNullOrEmpty(nom))
            {
                query = query.Where(p => p.nom.Contains(nom, StringComparison.OrdinalIgnoreCase));
            }

            // Filtrer par prénom si spécifié
            if (!string.IsNullOrEmpty(prenom))
            {
                query = query.Where(p => p.prenom.Contains(prenom, StringComparison.OrdinalIgnoreCase));
            }

            // Filtrer par sources si la liste n'est pas vide
            if (sourcesFiltrees != null && sourcesFiltrees.Count > 0)
            {
                query = query.Where(p => p.sources.Any(source => sourcesFiltrees.Contains(source)));
            }

            // Retourner la liste filtrée
            return query.ToList();

        } 

    }
}
