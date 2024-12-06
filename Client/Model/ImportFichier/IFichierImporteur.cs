using Client.VueModel.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.ImportFichier
{
    /// <summary>
    /// Interface définissant les méthodes pour importer des prospects à partir d'un fichier.
    /// </summary>
    public interface IFichierImporteur
    {

        /// <summary>
        /// Importe un fichier de prospects et retourne une liste de prospects sous forme de <see cref="ProspectVM"/>.
        /// </summary>
        /// <param name="chemin">Le chemin du fichier à importer.</param>
        /// <param name="source">La source associée aux prospects importés (par exemple, le nom ou l'identifiant de la campagne).</param>
        /// <returns>Une liste de prospects importés sous forme de <see cref="ProspectVM"/>.</returns>
        public List<ProspectVM> ImporterFichier(string chemin, string source);

    }
}
