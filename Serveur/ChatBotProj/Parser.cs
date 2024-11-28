using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Serveur.ChatBotProj
{
    internal class Parser : IParser
    {


        /// <summary>
        /// Convertit une chaîne en une valeur de l'énumération <see cref="ENUM_REPONSES"/>.
        /// Gère la casse, les espaces inutiles et les valeurs non définies.
        /// </summary>
        /// <param name="input">La chaîne à convertir.</param>
        /// <returns>La valeur correspondante de <see cref="ENUM_REPONSES"/> ou une valeur par défaut.</returns>
        public ENUM_REPONSES ParseReponse(string input)
        {
            // Normaliser la chaîne en supprimant les espaces et en mettant tout en majuscules
            string normalizedInput = string.IsNullOrWhiteSpace(input) ? string.Empty : input.Trim().ToUpper();

            // Tenter de convertir en ENUM_REPONSES ou retourner ENUM_REPONSES.TOUTES par défaut
            return Enum.TryParse(normalizedInput, true, out ENUM_REPONSES result) ? result : ENUM_REPONSES.TOUTES;
        }

    }
}
