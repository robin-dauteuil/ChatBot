
using Client.Exceptions;
using Client.VueModel.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Client.Model.ImportFichier
{
    /// <summary>
    /// Classe abstraite représentant un importeur de fichiers de prospects.
    /// Fournit des fonctionnalités de base pour valider les en-têtes et formater les numéros de téléphone.
    /// </summary>
    public abstract class FichierImporteur : IFichierImporteur
    {
        /// <summary>
        /// Tableau contenant les en-têtes attendus dans le fichier.
        /// </summary>
        protected string[] enTetesAttendus;

        /// <summary>
        /// Format de fichier attendu (exemple : "CSV").
        /// </summary>
        protected string format;

        /// <summary>
        /// Méthode abstraite pour importer un fichier de prospects.
        /// Doit être implémentée par les classes dérivées.
        /// </summary>
        /// <param name="chemin">Le chemin du fichier à importer.</param>
        /// <param name="source">La source associée aux prospects importés.</param>
        /// <returns>Une liste de prospects sous forme de <see cref="ProspectVM"/>.</returns>
        public abstract List<ProspectVM> ImporterFichier(string chemin, string source);

        /// <summary>
        /// Vérifie si la première ligne du fichier correspond aux en-têtes attendus.
        /// </summary>
        /// <param name="headerLine">Première ligne du fichier (en-tête).</param>
        /// <returns>Retourne true si les en-têtes correspondent, false sinon.</returns>
        protected bool EstEnTeteValide(string headerLine)
        {
            // Diviser la ligne d'en-tête en colonnes
            var enTetesTrouves = headerLine.Split(',');

            // Vérifier que le nombre d'en-têtes correspond et qu'ils sont identiques (insensible à la casse)
            return enTetesTrouves.Length == enTetesAttendus.Length &&
                   enTetesTrouves.SequenceEqual(enTetesAttendus, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Convertit un numéro de téléphone en un format standard français sans espaces.
        /// </summary>
        /// <param name="numero">Le numéro de téléphone à convertir.</param>
        /// <returns>Le numéro de téléphone au format standard français (ex : 0612345678).</returns>
        /// <exception cref="ExceptionNumTel">Lancée si le numéro de téléphone ne respecte pas le format français standard.</exception>
        protected string ConvertirNumeroFormatFrancaisSansEspace(string numero)
        {
            if(numero.Length < 10)
            {
                throw new ExceptionNumTel(Ressources.Strings.erreurMinTel10);
            }
            // Supprimer les espaces et les caractères inutiles
            numero = numero.Trim();
            numero = numero.Replace(" ", "");

            // Si le numéro commence par le préfixe international français (+33)
            if (numero.StartsWith("+33"))
            {
                // Remplacer +33 par 0 pour respecter le format français
                numero = "0" + numero.Substring(3);
            }

            return numero;
        }



    }
}
