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
        /// Convertit une chaîne de caractères en une valeur de l'énumération <see cref="ENUM_REPONSES"/>.
        /// Gère la casse et les variations courantes de valeurs.
        /// </summary>
        /// <param name="value">La chaîne de caractères à convertir.</param>
        /// <returns>La valeur de l'énumération correspondant à la chaîne fournie.</returns>
        /// <exception cref="ArgumentException">
        /// Lancée si la chaîne ne correspond pas à une valeur de <see cref="ENUM_REPONSES"/>.
        /// </exception>
        public ENUM_REPONSES ConvertMessageToResponse(string value)
        {
            

            // Normaliser la chaîne en supprimant les espaces et en la mettant en majuscules
            value = value.Trim().ToUpper();

            // Vérifier les correspondances pour chaque valeur de l'énum
            switch (value)
            {
                // Vérifier les correspondances spécifiques
                case "OUI":
                    return ENUM_REPONSES.OUI;
                case "NON":
                    return ENUM_REPONSES.NON;
                case "STOP":
                    return ENUM_REPONSES.STOP;
                default:
                    // Toute autre réponse est considérée comme libre, donc "TOUTES"
                    return ENUM_REPONSES.TOUTES;
            }
        }
    }
}
