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
        List<ProspectVM> Filtrer(List<ProspectVM> prospects, FiltresProspects filtres);
    }
}
