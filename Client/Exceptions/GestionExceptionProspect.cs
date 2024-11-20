using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Client.Exceptions
{
    class GestionExceptionProspect
    {
        public static void GererException(Exception ex)
        {
            string message = $"Erreur inattendue : {ex.Message}";
            string titre = "Erreur";

            switch (ex)
            {
                case InvalidOperationException:
                    message = $"Erreur : Aucun prospect sélectionné";
                    titre = "Erreur suppression";
                    break;

                case ExceptionNumTel:
                    message = ex.Message;
                    titre = "Erreur numéro de téléphone";
                    break;
            }

            MessageBox.Show(message, titre, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
