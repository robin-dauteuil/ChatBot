using Client.Exceptions;
using Client.VueModel;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour PageImporterProspects.xaml
    /// </summary>
    public partial class PageImporterProspects : Page
    {
        private ProspectsVM viewModel;

        private string chemin;
        public PageImporterProspects(ProspectsVM viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
        }


        /// <summary>
        /// Événement déclenché lorsque l'utilisateur clique sur le bouton "Choisir un Fichier CSV".
        /// </summary>
        private void btnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            // Crée une nouvelle instance d'OpenFileDialog
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Fichiers CSV (*.csv)|*.csv|Tous les fichiers (*.*)|*.*", // Filtre pour afficher uniquement les fichiers CSV
                Title = "Sélectionner un fichier CSV"
            };

            // Ouvre l'explorateur de fichiers
            if (openFileDialog.ShowDialog() == true)
            {
                // Affiche le chemin du fichier sélectionné dans le label
                chemin = openFileDialog.FileName;
                lblFilePath.Content = chemin;
            }

            
        }

        private async void Importer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Appeler la méthode d'importation et récupérer les résultats
                bool result = await this.viewModel.ImporterCSV(chemin, source.Text);

                // Afficher un message en fonction du résultat
                if (result)
                {
                    MessageBox.Show("L'importation des prospects a réussi !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("L'importation a échoué. Veuillez vérifier les données.", "Échec", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                // Utiliser la méthode centralisée pour gérer l'affichage de l'exception

                GestionExceptionFichier exception = new GestionExceptionFichier();
                exception.GererException(ex);
            }

        }




        

    }
}
