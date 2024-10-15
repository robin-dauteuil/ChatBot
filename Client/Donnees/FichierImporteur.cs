using Client.Model;
using Client.VueModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Donnees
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

            // Séparer les valeurs de la ligne d'en-tête et comparer directement avec les en-têtes attendus
            var enTetesTrouves = headerLine.Split(',');

            // Utiliser `SequenceEqual` pour comparer les deux séquences de chaînes
            return enTetesTrouves.Length == enTetesAttendus.Length && enTetesTrouves.SequenceEqual(enTetesAttendus, StringComparer.OrdinalIgnoreCase);
        }

        protected string ConvertirNumeroFormatFrancaisSansEspace(string numero)
        {
            // Retirer tous les espaces en début et en fin de chaîne
            numero = numero.Trim();

            // Retirer tous les espaces présents dans la chaîne
            numero = numero.Replace(" ", "");

            // Vérifier si le numéro commence par +33
            if (numero.StartsWith("+33"))
            {
                // Retirer le préfixe +33 et ajouter un zéro au début
                numero = "0" + numero.Substring(3);
            }

            // Retourner le numéro formaté sans espaces
            return numero;
        }

    }
}
