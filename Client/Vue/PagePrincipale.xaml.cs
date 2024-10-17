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
            this.TriParDefautDataGridProspects();

            // Capture l'événement SizeChanged pour fermer le popup lors du redimensionnement de la fenêtre
            this.SizeChanged += LorsRedimensionnementFenetre;

            // Gère la perte de focus de la fenêtre pour fermer le popup
            Window? parentWindow = Application.Current.MainWindow;
            if (parentWindow != null)
            {
                parentWindow.Deactivated += LorsDeLaPerteDeFocusDeLaFenetre;
            }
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
                this.MAJProspects();
            }
        }

        /// <summary>
        /// Met à jour l'affichage de la liste des prospects dans le datagrid
        /// </summary>
        private void MAJProspects()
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
        private void TriParDefautDataGridProspects()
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
        /// Gère l'événement de défilement de la molette de la souris ou du pavé tactile pour le DataGrid
        /// </summary>
        /// <param name="expediteur">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement de la molette de la souris</param>
        private void DataGrid_ApercuMoletteSouris(object expediteur, MouseWheelEventArgs e)
        {
            // Récupère le ScrollViewer associé au DataGrid
            ScrollViewer defileur = ObtenirDefileur(DataGridProspects);
            if (defileur != null)
            {
                // Calcule le nouveau décalage vertical
                double nouveauDecalageVertical = defileur.VerticalOffset - (e.Delta / 7.0);

                // Applique le nouveau décalage vertical
                defileur.ScrollToVerticalOffset(nouveauDecalageVertical);

                // Marque l'événement comme traité pour empêcher le comportement par défaut
                e.Handled = true;
            }
        }

        /// <summary>
        /// Recherche récursivement le ScrollViewer dans l'arbre visuel d'un élément
        /// </summary>
        /// <param name="objetDependance">L'objet de départ pour la recherche</param>
        /// <returns>Le ScrollViewer trouvé, ou null s'il n'est pas trouvé</returns>
        private ScrollViewer ObtenirDefileur(DependencyObject objetDependance)
        {
            ScrollViewer resultat = null;

            if (objetDependance is ScrollViewer)
            {
                // Si l'objet est déjà un ScrollViewer, on l'assigne directement
                resultat = objetDependance as ScrollViewer;
            }
            else
            {
                // Parcourt tous les enfants de l'objet
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(objetDependance) && resultat == null; i++)
                {
                    var enfant = VisualTreeHelper.GetChild(objetDependance, i);

                    // Appel récursif sur chaque enfant
                    resultat = ObtenirDefileur(enfant);
                }
            }

            // Retourne le ScrollViewer trouvé ou null si aucun n'a été trouvé
            return resultat;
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
                FermerPopup();
            }
            // Sinon, on l'ouvre
            else
            {
                OuvrirPopup();
            }
        }

        /// <summary>
        /// Méthode pour ouvrir le popup
        /// </summary>
        private void OuvrirPopup()
        {
            PopupMenu.IsOpen = true;
            AjouterButton.Content = "Ajouter ▲";
            AjouterButton.Style = (Style)Resources["BoutonAjouterPressed"];
            PopupMenu.Focus();

            // Ajoute un gestionnaire d'événements pour les clics en dehors du popup
            Mouse.AddMouseDownHandler(this, GestionnaireCLicsGlobauxPopup);
        }

        /// <summary>
        /// Méthode pour fermer le popup
        /// </summary>
        private void FermerPopup()
        {
            PopupMenu.IsOpen = false;
            AjouterButton.Content = "Ajouter ▼";
            AjouterButton.Style = (Style)Resources["BoutonAjouter"];

            // Retire le gestionnaire d'événements pour les clics
            Mouse.RemoveMouseDownHandler(this, GestionnaireCLicsGlobauxPopup);
        }

        /// <summary>
        /// Ferme le popup lors du redimensionnement de la fenêtre
        /// </summary>
        private void LorsRedimensionnementFenetre(object sender, SizeChangedEventArgs e)
        {
            if (PopupMenu.IsOpen)
            {
                FermerPopup();
            }
        }

        /// <summary>
        /// Ferme le popup si la fenêtre perd le focus
        /// </summary>
        private void LorsDeLaPerteDeFocusDeLaFenetre(object? sender, EventArgs e)
        {
            if (PopupMenu.IsOpen)
            {
                FermerPopup();
            }
        }

        /// <summary>
        /// Gère les clics globaux sur la fenêtre
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement de la souris</param>
        private void GestionnaireCLicsGlobauxPopup(object sender, MouseButtonEventArgs e)
        {
            // Vérifie si le clic est en dehors du popup et du bouton
            if (!PopupMenu.IsMouseOver && !AjouterButton.IsMouseOver)
            {
                FermerPopup();
            }
        }

        /// <summary>
        /// Gère l'événement quand la barre de recherche obtient le focus
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement</param>
        private void TextBoxRecherche_GotFocus(object sender, RoutedEventArgs e)
        {
            // Ajoute un gestionnaire d'événements pour les clics en dehors de la barre de recherche
            Mouse.AddMouseDownHandler(this, GestionnaireCLicsGlobauxRecherche);
        }

        /// <summary>
        /// Gère l'événement quand la barre de recherche perd le focus
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement</param>
        private void TextBoxRecherche_LostFocus(object sender, RoutedEventArgs e)
        {
            // Retire le gestionnaire d'événements pour les clics
            Mouse.RemoveMouseDownHandler(this, GestionnaireCLicsGlobauxRecherche);
        }

        /// <summary>
        /// Gère les clics globaux sur la fenêtre pour la barre de recherche
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement de la souris</param>
        private void GestionnaireCLicsGlobauxRecherche(object sender, MouseButtonEventArgs e)
        {
            // Vérifie si le clic est en dehors de la barre de recherche
            if (!TextBoxRecherche.IsMouseOver && TextBoxRecherche.IsFocused)
            {
                TextBoxRecherche.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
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

            // Gérer l'ajout à partir d'un CSV ici
            FenetreImporterFichier fenetreImporterFichier = new FenetreImporterFichier(prospectsVM);
            fenetreImporterFichier.Show();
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
            await prospectsVM.SupprimerProspect(prospectVMSelected);
        }

        private void DataGridProspects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            prospectVMSelected = (ProspectVM)DataGridProspects.SelectedItem;
        }

        /// <summary>
        /// Méthode appelée lors du clic sur le bouton "Filtrer"
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement</param>
        private void Filtrer_Click(object sender, RoutedEventArgs e)
        {
            Overlay.Visibility = Visibility.Visible; // Affiche l'overlay
            FilterPanel.Visibility = Visibility.Visible; // Affiche le panneau de filtre
        }

        /// <summary>
        /// Méthode appelée lors du clic sur le bouton "Appliquer les filtres"
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement</param>
        private void ApplyFilters_Click(object sender, RoutedEventArgs e)
        {
            Overlay.Visibility = Visibility.Collapsed;
            FilterPanel.Visibility = Visibility.Collapsed;
        }
    }
}
