using Client.VueModel;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour FenetreImporterFichierCSV.xaml
    /// </summary>
    public partial class FenetreImporterFichierCSV : Window
    {
        private ProspectsVM viewModel;

        public FenetreImporterFichierCSV(ProspectsVM viewModel)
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
                lblFilePath.Content = openFileDialog.FileName;
            }
        }
    }
}
