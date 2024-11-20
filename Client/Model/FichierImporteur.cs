using Client.VueModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model
{
    public abstract class FichierImporteur : IFichierImporteur
    {
        protected string[] enTetesAttendus;

        protected string format;

        public abstract List<ProspectVM> ImporterFichier(string chemin, string source);

        /// <summary>
        /// Vérifie si la première ligne du fichier correspond aux en-têtes attendus.
        /// </summary>
        /// <param name="headerLine">Première ligne du fichier CSV</param>
        /// <returns>Retourne true si les en-têtes correspondent, false sinon.</returns>
        protected bool EstEnTeteValide(string headerLine)
        {

            
            var enTetesTrouves = headerLine.Split(',');

            
            return enTetesTrouves.Length == enTetesAttendus.Length && enTetesTrouves.SequenceEqual(enTetesAttendus, StringComparer.OrdinalIgnoreCase);
        }

        protected string ConvertirNumeroFormatFrancaisSansEspace(string numero)
        {
            
            numero = numero.Trim();

            
            numero = numero.Replace(" ", "");

            
            if (numero.StartsWith("+33"))
            {
                // Retirer le préfixe +33 et ajouter un zéro au début
                numero = "0" + numero.Substring(3);
            }

           
            return numero;
        }

    }
}
