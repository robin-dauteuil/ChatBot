using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Vue.Paramètres
{
    /// <summary>
    /// Classe de validation pour les numéros de téléphone.
    /// </summary>
    public static class TelephoneValidateur
    {
        /// <summary>
        /// Valide si un numéro de téléphone est composé uniquement de chiffres et a une longueur de 10.
        /// </summary>
        /// <param name="telephone">Le numéro de téléphone à valider.</param>
        /// <returns>True si le numéro est valide, sinon False.</returns>
        public static bool EstValide(string telephone)
        {
            // Supprimer les espaces
            string telephoneSansEspaces = telephone.Replace(" ", "").Trim();

            // Vérifier si tous les caractères sont des chiffres et que la longueur est de 10
            return telephoneSansEspaces.All(char.IsDigit) && telephoneSansEspaces.Length == 10;
        }
    }

}
