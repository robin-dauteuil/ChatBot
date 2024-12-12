using Client.Model.Scenarioss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Client.Vue.Scenarioss.ArbreScenarios
{
    /// <summary>
    /// Fournit une association entre les états définis dans l'énumération EtatReponse et les couleurs correspondantes.
    /// </summary>
    class CouleursEtatReponse
    {
        private static readonly Dictionary<EtatReponse, SolidColorBrush> _couleursFondParEtat = new()
        {
            { EtatReponse.NEUTRE, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#d8d8d8")) },
            { EtatReponse.ACCORD, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#a5e0af")) },
            { EtatReponse.REFUS, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ea8888")) }
        };

        private static readonly Dictionary<EtatReponse, SolidColorBrush> _couleursBordureParEtat = new()
        {
            { EtatReponse.NEUTRE, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BABABA")) },
            { EtatReponse.ACCORD, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#5cb85c")) },
            { EtatReponse.REFUS, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#d9534f")) }
        };

        /// <summary>
        /// Récupère la couleur de fond associée à un état donné.
        /// </summary>
        /// <param name="etat">L'état dont on veut la couleur de fond</param>
        /// <returns>La couleur de fond associée à l'état</returns>
        /// <exception cref="ArgumentException">se lève si l'état n'est pas trouvé dans le dictionnaire</exception>
        public static SolidColorBrush ObtenirCouleurFond(EtatReponse etat)
        {
            if (_couleursFondParEtat.TryGetValue(etat, out var couleur))
            {
                return couleur;
            }
            throw new ArgumentException($"La couleur de fond pour le statut {etat} n'est pas définie.");
        }

        /// <summary>
        /// Récupère la couleur de bordure associée à un état donné.
        /// </summary>
        /// <param name="etat">L'état dont on veut la couleur de bordure</param>
        /// <returns>La couleur de bordure associée à l'état</returns>
        /// <exception cref="ArgumentException">se lève si l'état n'est pas trouvé dans le dictionnaire</exception>
        public static SolidColorBrush ObtenirCouleurBordure(EtatReponse etat)
        {
            if (_couleursBordureParEtat.TryGetValue(etat, out var couleur))
            {
                return couleur;
            }
            throw new ArgumentException($"La couleur de bordure pour le statut {etat} n'est pas définie.");
        }

        /// <summary>
        /// Récupère l'état associé à une couleur de fond donnée.
        /// </summary>
        /// <param name="couleur">Couleur de fond</param>
        /// <returns>Etat correspondant</returns>
        /// <exception cref="ArgumentException">se lève si la couleur n'est pas dans le dictionnaire</exception>
        public static EtatReponse ObtenirEtatSuivantCouleurFond(SolidColorBrush couleur)
        {
            foreach (var pair in _couleursFondParEtat)
            {
                if (pair.Value.Color == couleur.Color)
                {
                    return pair.Key;
                }
            }
            throw new ArgumentException($"Le statut pour la couleur {couleur} n'est pas défini.");
        }
    }
}
