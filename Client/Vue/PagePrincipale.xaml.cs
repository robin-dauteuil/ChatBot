using Client.Exceptions;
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

        private FenetreFiltrerProspect _fenetreFiltrer = null;
        FenetreImporterFichier fenetreImporterFichier = null;
        public PagePrincipale(Frame frame)
        {
            InitializeComponent();
            this.parent = frame;
            // Récupération des prospects depuis le serveur
            this.prospectsVM = new ProspectsVM(new Model.Prospects());
            this.prospectsVM.PropertyChanged += prospectsVM_PropertyChanged;
            
            DataContext = this;
            
            this.prospectsVM.SetProspects();
            

            VoirAvecListeNoire.IsChecked = false;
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

            //Code a enlever après
            IEnumerable<ProspectVM> listProspects = Enumerable.Empty<ProspectVM>();
            if (VoirAvecListeNoire.IsChecked.HasValue)
            {
                if (VoirAvecListeNoire.IsChecked.Value)
                {
                    listProspects = this.prospectsVM.listeProspects;
                }
                else
                {
                    listProspects = this.prospectsVM.listeProspects.Where(prospect => prospect.statut != Statut.LISTE_NOIRE);
                }
            }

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

            try
            {
                List<ProspectVM> listeVM = prospectsVM.ListeProspectsSelectionnes();
                if (listeVM.Count == 0) { throw new InvalidOperationException(); }

                // Afficher le message de confirmation
                bool confirmation = AfficherMessageConfirmation("Êtes-vous sûr de vouloir supprimer les prospects sélectionnés ?", "Confirmation de suppression");

                // Si l'utilisateur confirme, procéder à la suppression
                if (confirmation)
                {
                    await prospectsVM.SupprimerProspect();
                    System.Windows.MessageBox.Show("Prospects supprimés avec succès.", "Suppression réussie", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                // Gérer les exceptions en appelant GestionExceptionProspect
                GestionExceptionProspect.GererException(ex);
            }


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

        private void VoirAvecListeNoire_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProspects();
        }

        private void VoirAvecListeNoire_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateProspects();
        }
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


        private  bool AfficherMessageConfirmation(string message, string titre)
        {
            // Affiche une boîte de message avec Oui et Non
            MessageBoxResult result = System.Windows.MessageBox.Show(message, titre, MessageBoxButton.YesNo, MessageBoxImage.Question);

            // Si l'utilisateur clique sur Oui, retourner true, sinon false
            return result == MessageBoxResult.Yes;
        }
    }
}
