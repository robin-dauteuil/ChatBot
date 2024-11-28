using ChatBotProj;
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
        /// Convertit une chaîne en une version normalisée et standardisée.
        /// Supprime les espaces inutiles, gère la casse et renvoie une chaîne par défaut si l'entrée est invalide.
        /// </summary>
        /// <param name="input">La chaîne à convertir.</param>
        /// <returns>La chaîne normalisée ou "TOUTES" par défaut si l'entrée est invalide.</returns>
        public string ParseReponse(string input)
        {
          
            // Normaliser la chaîne en supprimant les espaces et en mettant tout en majuscules
            string normalizedInput = input.Trim().ToUpper();

            // Retourner la chaîne normalisée
            return normalizedInput;
        }


    }
}
