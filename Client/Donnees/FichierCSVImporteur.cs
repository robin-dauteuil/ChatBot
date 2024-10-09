using Client.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.IO;
using Client.VueModel;

namespace Client.Donnees
{
    internal class FichierCSVImporteur : IFichierImporteur
    {




        public List<ProspectVM>   ImporterFichierProspects(string chemin, string source)
        {
            List<ProspectVM> listeProspects = new List<ProspectVM>();

            
            using (var reader = new StreamReader(chemin))
            {
                // Lire la première ligne du fichier (en-tête)
                var enTete = reader.ReadLine();

                // Vérifier les en-têtes
                if (!EstEnTeteValide(enTete))
                {
                    throw new FormatException("Les en-têtes du fichier CSV ne sont pas valides. Les en-têtes attendus sont : 'Nom', 'Prenom', 'Telephone'.");
                }
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');


                    ProspectVM prospectVM = new ProspectVM(new Prospect(0, values[0], values[1], values[2], DateTime.Now, false, Statut.NON_CONTACTE));//, source);
                    prospectVM.sources.Add(source);
                    listeProspects.Add(prospectVM);

                    
                }
            }
            return listeProspects;
        }


        /// <summary>
        /// Vérifie si la première ligne du fichier correspond aux en-têtes attendus.
        /// </summary>
        /// <param name="headerLine">Première ligne du fichier CSV</param>
        /// <returns>Retourne true si les en-têtes correspondent, false sinon.</returns>
        private static bool EstEnTeteValide(string headerLine)
        {
            bool result = false;
            // Les en-têtes attendus
            var enTetesAttendus = new string[] { "Nom", "Prenom", "Telephone" };

            // Séparer les valeurs de la ligne d'en-tête
            var enTetesTrouves = headerLine.Split(',');

            // Comparer chaque en-tête trouvé avec l'en-tête attendu
            for (int i = 0; i < enTetesAttendus.Length; i++)
            {
                if (enTetesTrouves.Length <= i || !enTetesTrouves[i].Equals(enTetesAttendus[i], StringComparison.OrdinalIgnoreCase))
                {
                    result = false;
                }
            }

            result = true;
            return result;
        }
    }
}
