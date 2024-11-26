using Client.VueModel.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.ImportFichier
{
    public interface IFichierImporteur
    {

        public List<ProspectVM> ImporterFichier(string chemin, string source);

    }
}
