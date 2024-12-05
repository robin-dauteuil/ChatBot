using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Classe responsable de l'analyse et du traitement des réponses fournies par les prospects.
    /// Implémente l'interface <see cref="IParser"/>.
    /// </summary>
    internal class Parser : IParser
    {

        /// <summary>
        /// Analyse une réponse fournie par un prospect et renvoie une version normalisée ou modifiée.
        /// </summary>
        /// <param name="value">
        /// La réponse brute fournie par le prospect.
        /// </param>
        /// <returns>
        /// Une chaîne représentant la réponse traitée et normalisée.
        /// Par exemple, des espaces superflus ou des caractères spéciaux peuvent être supprimés.
        /// </returns>
        public string ParseReponse(string input)
        {
          
            // Normaliser la chaîne en supprimant les espaces et en mettant tout en majuscules
            string normalizedInput = input.Trim().ToUpper();

            // Retourner la chaîne normalisée
            return normalizedInput;
        }


    }
}
