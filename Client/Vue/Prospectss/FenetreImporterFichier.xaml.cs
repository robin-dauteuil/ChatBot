using Client.Exceptions;
using Microsoft.Win32;
using System;
using System.IO;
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
using Client.Model;
using HandyControl.Data;
using MessageBox = HandyControl.Controls.MessageBox;
using Client.Model.ImportFichier;
using Client.VueModel.Prospectss;
using Client.Reseau;

namespace Client.Vue.Prospectss
{
    /// <summary>
    /// Logique d'interaction pour FenetreImporterFichier.xaml
    /// </summary>
    public partial class FenetreImporterFichier : Window
    {

        private ProspectsVM viewModel;

        private string chemin;
        public FenetreImporterFichier(ProspectsVM viewModel)
        {
            InitializeComponent();
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Ressources/logo.ico"));

            this.viewModel = viewModel;
            btnValidate.IsEnabled = false; // Désactiver le bouton Valider au démarrage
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
                Title = "Sélectionner un fichier CSV",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) // Démarrer depuis le bureau
            };

            // Ouvre l'explorateur de fichiers
            if (openFileDialog.ShowDialog() == true)
            {
                // Affiche le chemin du fichier sélectionné dans le label
                chemin = openFileDialog.FileName;
                string fileName = System.IO.Path.GetFileName(chemin);

                // Afficher uniquement le nom du fichier dans le TextBlock
                lblFilePath.Text = $"Fichier sélectionné : {fileName}";
                VerifierEtatBoutonValider();
            }


        }

        /// <summary>
        /// Événement déclenché lorsque le texte de la source change.
        /// </summary>
        private void source_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Vérifier si les conditions pour activer le bouton Valider sont remplies
            VerifierEtatBoutonValider();
        }

        private async void Importer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IFichierImporteur importeurCSV = new FichierCSVImporteur();
                List<ProspectVM> listeVm = new List<ProspectVM>();
                listeVm = importeurCSV.ImporterFichier(chemin, source.Text);
                StringBuilder message = await this.viewModel.ProspectInfoImporter(this.viewModel.ConvertirListeEnProspects(listeVm));
                MessageBoxResult result = MessageBoxResult.Yes;
                if (message.Length > 0)
                {
                    result = MessageBox.Show(new MessageBoxInfo
                    {
                        Message = message.ToString(),
                        Caption = "Importation de prospects",
                        Button = MessageBoxButton.YesNo,
                        IconBrushKey = ResourceToken.AccentBrush,
                        IconKey = ResourceToken.WarningGeometry,
                        StyleKey = "MessageBoxCustom"
                    });
                }
                // Afficher une MessageBox avec le message


                if (result == MessageBoxResult.Yes)
                {
                    // L'utilisateur a choisi de continuer l'importation
                    ApiReponse apiReponse = await this.viewModel.ImporterCSV(listeVm);

                    switch (apiReponse.Success)
                    {
                        case 0: // cas : aucun problème
                            MessageBox.Show(new MessageBoxInfo
                            {
                                Message = apiReponse.Message,
                                Caption = "Succès",
                                Button = MessageBoxButton.OK,
                                IconBrushKey = ResourceToken.SuccessBrush,
                                IconKey = ResourceToken.SuccessGeometry,
                                StyleKey = "MessageBoxCustom"
                            });
                            this.Close();
                            break;
                        case 1: // cas : au moins 1 prospect ignoré
                            MessageBox.Show(new MessageBoxInfo
                            {
                                Message = apiReponse.Message,
                                Caption = "Succès",
                                Button = MessageBoxButton.OK,
                                IconBrushKey = ResourceToken.SuccessBrush,
                                IconKey = ResourceToken.SuccessGeometry,
                                StyleKey = "MessageBoxCustom"
                            });
                            this.Close();
                            break;
                        default: // cas : Aucun prospect valide, erreur ajout bdd, erreur générale
                            MessageBox.Show(new MessageBoxInfo
                            {
                                Message = apiReponse.Message,
                                Caption = "Échec",
                                Button = MessageBoxButton.OK,
                                IconBrushKey = ResourceToken.AccentBrush,
                                IconKey = ResourceToken.WarningGeometry,
                                StyleKey = "MessageBoxCustom"
                            });
                            break;
                        
                    }
                }
            }
            catch (ExceptionReseau ex)
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = ex.Message,
                    Caption = "Erreur réseau",
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.ErrorGeometry,
                    StyleKey = "MessageBoxCustom"
                });
            }
            catch (Exception ex)
            {
                // Utiliser la méthode centralisée pour gérer l'affichage de l'exception
                GestionExceptionFichier.GererException(ex);
                AffichageErreurProspect.AfficherMessage(ex);
            }

        }

        /// <summary>
        /// Vérifie si les conditions pour activer le bouton Valider sont remplies (fichier sélectionné et source renseignée).
        /// </summary>
        private void VerifierEtatBoutonValider()
        {
            // Activer le bouton Valider seulement si un fichier est sélectionné et une source est renseignée
            btnValidate.IsEnabled = !string.IsNullOrEmpty(chemin) && !string.IsNullOrEmpty(source.Text);
            btnValidate.Cursor = Cursors.Hand;
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
