using Client.Model;
using Client.VueModel;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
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
using Xceed.Wpf.Toolkit;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;
using MessageBox = System.Windows.MessageBox;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour PagePrincipale.xaml
    /// </summary>
    public partial class PagePrincipale : Page
    {
        private ProspectsVM prospectsVM;
        private Frame parent;
        private ProspectVM prospectVMSelected;
        private FenetreFiltrerProspect _fenetreFiltrer;
        private FenetreImporterFichier fenetreImporterFichier;

        public PagePrincipale(Frame frame)
        {
            InitializeComponent();
            this.parent = frame;
            // Récupération des prospects depuis le serveur
            this.prospectsVM = new ProspectsVM(new Model.Prospects());
            this.prospectsVM.PropertyChanged += prospectsVM_PropertyChanged;
            this.prospectsVM.SetProspects();
            DataContext = this;

            // Tri par défault du datagrid (ordre décroissant des dates d'import)
            this.DefaultSortDataGridProspects();

            // Capture l'événement SizeChanged pour fermer le popup lors du redimensionnement de la fenêtre
            this.SizeChanged += OnWindowSizeChanged;

            // Gère la perte de focus de la fenêtre pour fermer le popup
            Window? parentWindow = Application.Current.MainWindow;
            if (parentWindow != null)
            {
                parentWindow.Deactivated += OnWindowDeactivated;
            }
             

            //this.Loaded += PagePrincipale_Loaded;
        }

        /// <summary>
        /// Met à jour la liste des prospects à chaque modification de celle-ci
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void prospectsVM_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "listeProspects")
            {
                this.UpdateProspects();
            }
        }

        /// <summary>
        /// Met à jour l'affichage de la liste des prospects dans le datagrid
        /// </summary>
        private void UpdateProspects()
        {
            this.DataGridProspects.Items.Clear();

            IEnumerable<ProspectVM> listProspects = this.prospectsVM.listeProspects;

            foreach (ProspectVM prospect in listProspects)
            {
                this.DataGridProspects.Items.Add(prospect);
            }

            // Affichage d'un texte "Aucun prospect" le datagrid est vide (pas de prospect)
            if (DataGridProspects.Items.Count == 0) TexteAucunProspect.Visibility = Visibility.Visible;
            else TexteAucunProspect.Visibility = Visibility.Hidden;
        }

        /// <summary>
        /// Permet de trier le datagrid par date d'import (tri décroissant)
        /// </summary>
        private void DefaultSortDataGridProspects()
        {
            var column = DataGridProspects.Columns.FirstOrDefault(c => c.SortMemberPath == "dateImport");
            if (column != null)
            {
                DataGridProspects.Items.SortDescriptions.Clear();
                DataGridProspects.Items.SortDescriptions.Add(new SortDescription(column.SortMemberPath, ListSortDirection.Descending));
                column.SortDirection = ListSortDirection.Descending;
            }
        }

        /// <summary>
        /// Méthode qui se déclenche lorsque la page est chargée (pour test en dur)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PagePrincipale_Loaded(object sender, RoutedEventArgs e)
        {
            // Créer une liste de prospects (par exemple)
            List<Prospect> prospects = new List<Prospect>()
            {
                new Prospect(0, "Dupont", "Jean", "0123456789", DateTime.Now.AddDays(-10)),
                new Prospect(1, "Durand", "Sophie", "0987654321", DateTime.Now.AddDays(-5)),
                new Prospect(2, "Martin", "Pierre", "0654321987", DateTime.Now.AddDays(-2)),
                new Prospect(3, "Bernard", "Claire", "0612345678", DateTime.Now.AddDays(-15)),
                new Prospect(4, "Roux", "Marc", "0634567890", DateTime.Now.AddDays(-20)),
                new Prospect(5, "Leclerc", "Lucie", "0789456123", DateTime.Now.AddDays(-7)),
                new Prospect(6, "Moreau", "Paul", "0623456789", DateTime.Now.AddDays(-30)),
                new Prospect(7, "Lefevre", "Julie", "0745123487", DateTime.Now.AddDays(-25)),
                new Prospect(8, "Giraud", "Vincent", "0756231987", DateTime.Now.AddDays(-18)),
                new Prospect(9, "Petit", "Camille", "0765432198", DateTime.Now.AddDays(-3))
            };

            // Assigner la liste de prospects au DataGrid
            DataGridProspects.ItemsSource = prospects;
        }


        /// <summary>
        /// Logique lors du clic sur le bouton "Ajouter"
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement</param>
        private void AjouterButton_Click(object sender, RoutedEventArgs e)
        {
            // Si le popup est déjà ouvert, on le ferme
            if (PopupMenu.IsOpen)
            {
                ClosePopup();
            }
            // Sinon, on l'ouvre
            else
            {
                OpenPopup();
            }
        }

        /// <summary>
        /// Méthode pour ouvrir le popup
        /// </summary>
        private void OpenPopup()
        {
            PopupMenu.IsOpen = true;
            AjouterButton.Content = "Ajouter ▲";
            AjouterButton.Style = (Style)Resources["BoutonAjouterPressed"];
            PopupMenu.Focus();
        }

        /// <summary>
        /// Méthode pour fermer le popup
        /// </summary>
        private void ClosePopup()
        {
            PopupMenu.IsOpen = false;
            AjouterButton.Content = "Ajouter ▼";
            AjouterButton.Style = (Style)Resources["BoutonAjouter"];
        }

        /// <summary>
        /// Ferme le popup lors du redimensionnement de la fenêtre
        /// </summary>
        private void OnWindowSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (PopupMenu.IsOpen)
            {
                ClosePopup();
            }
        }

        /// <summary>
        /// Ferme le popup si la fenêtre perd le focus
        /// </summary>
        private void OnWindowDeactivated(object? sender, EventArgs e)
        {
            if (PopupMenu.IsOpen)
            {
                ClosePopup();
            }
        }

        /// <summary>
        /// Clic sur le bouton "Ajouter manuellement"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AjouterManuellement_Click(object sender, RoutedEventArgs e)
        {
            this.AjouterButton_Click(AjouterButton, new RoutedEventArgs()); // Ne pas enlever

            // Gérer l'ajout manuel ici
            AjoutManuelProspect window = new AjoutManuelProspect(prospectsVM);
            window.Show();
            
        }

        /// <summary>
        /// Clic sur le bouton "Ajouter à partir d'un CSV"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AjouterCSV_Click(object sender, RoutedEventArgs e)
        {
            this.AjouterButton_Click(AjouterButton, new RoutedEventArgs()); // Ne pas enlever

            if (fenetreImporterFichier != null)
            {
                fenetreImporterFichier.Activate();
            }
            else
            {
                fenetreImporterFichier = new FenetreImporterFichier(prospectsVM);
                fenetreImporterFichier.Show();
                fenetreImporterFichier.Closed += (s, args) => fenetreImporterFichier = null;
            }
        }
        private void DataGridProspects_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Vérifier si la source de l'événement est bien une ligne du DataGrid
            if (sender is DataGrid datagrid && datagrid.SelectedItem is ProspectVM prospectVM)
            {
                // Récupérer le prospect sélectionné

                // Ouvrir la nouvelle page en passant le prospect en paramètre
                // Remplacez 'NouvellePage' par le nom de votre page
                ProfilProspect page = new ProfilProspect(parent, prospectsVM, prospectVM);
                parent.Navigate(page);
            }
        }

        private async void SuppressionProspect_Button(object sender, RoutedEventArgs e)
        {
            await prospectsVM.SupprimerListProspects();
        }

        private void DataGridProspects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            prospectVMSelected = (ProspectVM)DataGridProspects.SelectedItem;
            if (prospectVMSelected != null)
            {
                if (prospectVMSelected.statut == Statut.LISTE_NOIRE)
                {
                    listeNoireMenuItem.Header = "Retirer de la liste noire";
                    ModifierProspectMenuItem.Visibility = Visibility.Collapsed;
                    SupprimerProspectMenuItem.Visibility = Visibility.Collapsed;
                }
                else
                {
                    listeNoireMenuItem.Header = "Ajouter à la liste noire";
                    ModifierProspectMenuItem.Visibility = Visibility.Visible;
                    SupprimerProspectMenuItem.Visibility = Visibility.Visible;
                }
            }
        }
        private void ModifierProspect_Click(object sender, RoutedEventArgs e)
        {
            // Get the selected ProspectVM
            if (DataGridProspects.SelectedItem is ProspectVM prospectVM)
            {
                FenetreModificationProspect fenetreModificationProspect = new FenetreModificationProspect(prospectsVM, prospectVM);
                fenetreModificationProspect.Show();
            }
        }

        private async void ListeNoireProspect_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridProspects.SelectedItem is ProspectVM prospectVM)
            {
                if (prospectVM.statut != Statut.LISTE_NOIRE)
                {
                    await prospectsVM.AjouterListeNoireProspect(prospectVM);
                }
                else
                {
                    FenetreModificationProspect fenetreModificationProspect = new FenetreModificationProspect(prospectsVM, prospectVM, true);
                    fenetreModificationProspect.ShowDialog();

                    
                    if (fenetreModificationProspect.ModificationEffectue)
                    {
                        bool res = await prospectsVM.RetirerListeNoireProspect(prospectVM.idProspect);

                        if (res)
                        {
                            MessageBox.Show("Prospect retiré de la liste noire avec succès.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("Erreur lors du retrait du prospect de la liste noire.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }

        private async void SupprimerProspect_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridProspects.SelectedItem is ProspectVM prospectVM)
            {
                // confirmation par l'utilisateur
                MessageBoxResult result = MessageBox.Show("Voulez-vous vraiment supprimer définitivement ce prospect ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.No)
                {
                    return; // on annule la modification
                }
                else
                {
                    bool res = await prospectsVM.SupprimerProspect(prospectVM);
                    if (res)
                    {
                        MessageBox.Show("Prospect supprimé avec succès.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Erreur lors de la suppression du prospect.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }


        /*
        private void VoirAvecListeNoire_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProspects();
        }

        private void VoirAvecListeNoire_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateProspects();
        }*/


        private void Click_Filtrer(object sender, RoutedEventArgs e)
        {
            if (_fenetreFiltrer != null)
            {
                _fenetreFiltrer.Activate();
            }
            else
            {
                // Sinon, créer une nouvelle fenêtre et la stocker dans la variable
                _fenetreFiltrer = new FenetreFiltrerProspect(this.prospectsVM);
                _fenetreFiltrer.Show();
                _fenetreFiltrer.Closed += (s, args) => _fenetreFiltrer = null;
            }
        }

        private async void rechercheTextChange(object sender, TextChangedEventArgs e)
        {
            WatermarkTextBox textBox = sender as WatermarkTextBox;

            if (textBox != null)
            {
                // Vérifiez si le texte est vide
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    // Appeler la méthode souhaitée si la TextBox est vide
                    await prospectsVM.SetProspects();
                }
            }

            await this.prospectsVM.RechercherProspect(rechercheTextBox.Text);
        }


        private async void Click_Reinit(object sender, RoutedEventArgs e)
        {
            await prospectsVM.SetProspects();
        }


        private void HeaderCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            SetAllItemsSelection(true);
        }

        private void HeaderCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            SetAllItemsSelection(false);
        }

        private void SetAllItemsSelection(bool isSelected)
        {

            foreach (var item in DataGridProspects.Items)
            {
                if (item is ProspectVM prospect)
                {
                    prospect.EstSelectionne = isSelected;
                }
            }
            DataGridProspects.Items.Refresh();
        }


        private bool AfficherMessageConfirmation(string message, string titre)
        {
            // Affiche une boîte de message avec Oui et Non
            MessageBoxResult result = System.Windows.MessageBox.Show(message, titre, MessageBoxButton.YesNo, MessageBoxImage.Question);

            // Si l'utilisateur clique sur Oui, retourner true, sinon false
            return result == MessageBoxResult.Yes;
        }
    }
}
