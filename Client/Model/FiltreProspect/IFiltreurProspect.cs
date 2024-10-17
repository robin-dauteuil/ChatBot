using Client.VueModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.FiltreProspect
{
    public interface IFiltreurProspect
    {
        Task<List<ProspectVM>> Filtrer(List<ProspectVM> prospects, FiltresProspects filtres);

        Task<List<ProspectVM>> Rechercher(List<ProspectVM> prospects, string recherche);
    }
}
