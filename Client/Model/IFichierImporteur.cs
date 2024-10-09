using Client.VueModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model
{
    public interface IFichierImporteur
    {
        public List<ProspectVM> ImporterFichierProspects(string chemin, string source);

    }
}
