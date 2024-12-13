using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Client.Exceptions
{
    /// <summary>
    /// Classe de gestion des exceptions spécifiques à l'application.
    /// Permet de capturer les exceptions et d'afficher des messages d'erreur adaptés à l'utilisateur.
    /// </summary>
    class AffichageErreurProspect
    {
        /// <summary>
        /// Méthode pour gérer les exceptions en fonction de leur type.
        /// Affiche une boîte de dialogue contenant le message d'erreur approprié.
        /// </summary>
        /// <param name="ex">L'exception à traiter.</param>
        public static void AfficherMessage(Exception ex)
        {
            // Message par défaut pour les erreurs inattendues
            string message = $"{Ressources.Strings.erreurInatendue}: {ex.Message}";
            string titre = Ressources.Strings.erreur;

            // Gestion des cas spécifiques d'exceptions
            switch (ex)
            {
                case InvalidOperationException:
                    // Exception liée à une opération invalide, comme la suppression sans sélection
                    message = Ressources.Strings.erreur+ Ressources.Strings.aucunProspect;
                    titre = Ressources.Strings.erreurSupp;
                    break;

                case ExceptionNumTel:
                    // Exception personnalisée pour les erreurs de numéro de téléphone
                    message = ex.Message;
                    titre = Ressources.Strings.erreurTel;
                    break;
            }

            // Affichage de la boîte de dialogue avec le message d'erreur
            MessageBox.Show(message, titre, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
