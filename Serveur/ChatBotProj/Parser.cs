using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBotProj
{

    internal class Parser : IParser
    {


        /// <summary>
        /// Standardise une chaîne en supprimant les espaces superflus et en la transformant en majuscules.
        /// </summary>
        /// <param name="value">La chaîne d'entrée à standardiser.</param>
        /// <returns>Une chaîne standardisée.</returns>
        /// <exception cref="ArgumentException">Si la chaîne est nulle ou vide.</exception>
        public string StandardizeMessage(string value)
        {
            // Vérifie que l'entrée n'est pas nulle ou vide
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("La valeur fournie est vide ou nulle.");
            }

            // Supprime les espaces superflus et transforme la chaîne en majuscules
            return value.Trim().ToUpper();
        }
    }
    }
}
