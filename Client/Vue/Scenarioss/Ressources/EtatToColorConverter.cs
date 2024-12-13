using Client.Model.Scenarioss;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace Client.Vue.Scenarioss.ArbreScenarios
{
    /// <summary>
    /// Convertisseur d'état en couleur pour une utilisation dans une interface WPF.
    /// Implémente l'interface IValueConverter pour permettre la conversion dans les liaisons de données.
    /// </summary>
    public class EtatToColorConverter : IValueConverter
    {
        /// <summary>
        /// Convertit une valeur d'état (EtatReponse) en une couleur (SolidColorBrush).
        /// </summary>
        /// <param name="value">L'état à convertir, de type EtatReponse.</param>
        /// <param name="targetType">Le type cible de la conversion (non utilisé ici).</param>
        /// <param name="parameter">Un paramètre supplémentaire pour la conversion (non utilisé ici).</param>
        /// <param name="culture">La culture à utiliser dans la conversion (non utilisée ici).</param>
        /// <returns>Un SolidColorBrush correspondant à l'état fourni.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            SolidColorBrush color;

            // Vérifie si la valeur est de type EtatReponse
            if (value is EtatReponse etat)
            {
                // Détermine la couleur en fonction de l'état
                color = etat switch
                {
                    EtatReponse.NEUTRE => new SolidColorBrush(Colors.Gray),
                    EtatReponse.ACCORD => new SolidColorBrush(Colors.Green),
                    EtatReponse.REFUS => new SolidColorBrush(Colors.Red),
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
            else
            {
                // Si la valeur n'est pas de type EtatReponse, retourne une couleur noire par défaut
                color = new SolidColorBrush(Colors.Gray);
            }

            return color;
        }

        /// <summary>
        /// Convertit une valeur en sens inverse, de la couleur vers l'état.
        /// Non implémenté car cette conversion n'est pas nécessaire dans ce scénario.
        /// </summary>
        /// <param name="value">La valeur à convertir en état (non utilisé).</param>
        /// <param name="targetType">Le type cible de la conversion (non utilisé).</param>
        /// <param name="parameter">Un paramètre supplémentaire pour la conversion (non utilisé).</param>
        /// <param name="culture">La culture à utiliser dans la conversion (non utilisée).</param>
        /// <returns>Cette méthode lève une exception NotImplementedException.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // La conversion inverse n'est pas implémentée car elle n'est pas nécessaire
            throw new NotImplementedException();
        }
    }

}
