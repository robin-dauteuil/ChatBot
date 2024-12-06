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
    /// Classe utilitaire pour gérer les exceptions liées à la manipulation de fichiers.
    /// Fournit une méthode pour afficher des messages d'erreur adaptés aux différents types d'exceptions.
    /// </summary>
    public class GestionExceptionFichier
    {

        /// <summary>
        /// Gère les exceptions en affichant un message d'erreur adapté à l'utilisateur.
        /// </summary>
        /// <param name="ex">L'exception levée lors de l'opération.</param>
        public static void GererException(Exception ex)
        {
            string message = $"Erreur inattendue : {ex.Message}";
            string titre = "Erreur";

            switch (ex)
            {
                case FileNotFoundException _:
                    message = $"Erreur : Le fichier spécifié est introuvable. Détails : {ex.Message}";
                    titre = "Erreur de fichier";
                    break;

                case FormatException _:
                    message = $"Erreur de format : {ex.Message}";
                    titre = "Erreur de format";
                    break;

                case IOException _:
                    message = $"Le fichier est déjà utilisé par un autre processus. Veuillez fermer l'autre application avant de réessayer. Détails : {ex.Message}";
                    titre = "Erreur de fichier";
                    break;

                default:
                    message = $"Erreur inattendue lors de l'importation : {ex.Message}";
                    titre = "Erreur";
                    break;
            }

            // Afficher le message dans une boîte de dialogue
            MessageBox.Show(message, titre, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
