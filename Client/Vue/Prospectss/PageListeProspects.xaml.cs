using Client.Model;
using Client.Exceptions;
using HandyControl.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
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
using MessageBox = HandyControl.Controls.MessageBox;
using Client.ChatBotProj.Vue;
using Client.Reseau;
using Client.Model.Prospectss.FiltreProspect;
using Client.Model.Prospectss;
using Client.VueModel.Prospectss;

namespace Client.Vue.Prospectss
{
    /// <summary>
    /// Logique d'interaction pour PagePrincipale.xaml
    /// </summary>
    public partial class PageListeProspects : Page
    {
        private ProspectsVM prospectsVM;
        private Frame parent;
        private ProspectVM prospectVMSelected;
        private VueFiltrerProspect _fenetreFiltrer;
        private FenetreImporterFichier fenetreImporterFichier;
        private FiltresProspects filtres = new FiltresProspects();

        public FiltresProspects Filtres { get => filtres; }

        public PageListeProspects(Frame frame, ProspectsVM prospectsVM)
        {
            InitializeComponent();
            this.parent = frame;
            // Récupération des prospects depuis le serveur
            this.prospectsVM = prospectsVM;
            this.prospectsVM.SetProspects();
            this.prospectsVM.PropertyChanged += prospectsVM_PropertyChanged;
            DataContext = this;

            // Capture l'événement SizeChanged pour fermer le popup lors du redimensionnement de la fenêtre
            this.SizeChanged += LorsRedimensionnementFenetre;

            Mouse.AddMouseDownHandler(this, GestionnaireCLicsGlobauxDataGrid);

            // Gère la perte de focus de la fenêtre pour fermer le popup
            Window? parentWindow = Application.Current.MainWindow;
            if (parentWindow != null)
            {
                parentWindow.Deactivated += LorsDeLaPerteDeFocusDeLaFenetre;
            }

            // Tri par défaut du DataGrid
            TriParDefautDataGridProspects();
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
            IEnumerable<ProspectVM> listProspects = new List<ProspectVM>();

            try
            {
                listProspects = this.prospectsVM.listeProspects;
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

            foreach (ProspectVM prospect in listProspects)
            {
                this.DataGridProspects.Items.Add(prospect);
            }

            // Affichage d'un texte "Aucun prospect" le datagrid est vide (pas de prospect)
            if (DataGridProspects.Items.Count == 0) TexteAucunProspect.Visibility = Visibility.Visible;
            else TexteAucunProspect.Visibility = Visibility.Hidden;

            // Rafraîchir le tri en cours
            RefreshDataGridSorting();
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
        /// Gère les clics globaux sur la fenêtre pour le DataGrid
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement de la souris</param>
        private void GestionnaireCLicsGlobauxDataGrid(object sender, MouseButtonEventArgs e)
        {
            // Vérifie si le clic est en dehors du DataGrid
            if (!IsMouseOverDataGrid(e.OriginalSource as DependencyObject))
            {
                DataGridProspects.UnselectAll();
            }
        }

        /// <summary>
        /// Vérifie si la souris est au-dessus du DataGrid.
        /// </summary>
        /// <param name="element">Élément de dépendance à vérifier.</param>
        /// <returns>True si la souris est au-dessus du DataGrid, sinon false.</returns>
        private bool IsMouseOverDataGrid(DependencyObject element)
        {
            // Si l'élément est null, on retourne false
            if (element == null) return false;

            // Si on trouve un DataGridRow ou une DataGridCell dans les parents, on est sur le DataGrid
            while (element != null)
            {
                if (element is DataGridRow || element is DataGridCell || element is DataGrid)
                    return true;

                element = VisualTreeHelper.GetParent(element);
            }

            return false;
        }

        /// <summary>
        /// Empêche la sélection de la ligne lors du clic sur la case à cocher
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            // Gère manuellement le cochage/décochage de la checkbox
            if (sender is CheckBox checkBox)
            {
                checkBox.IsChecked = !checkBox.IsChecked;
            }

            // Empêche la propagation de l'événement (donc empêche la sélection de la ligne)
            e.Handled = true;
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
            FenetreAjoutManuel window = new FenetreAjoutManuel(prospectsVM);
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
                PageProfilProspect page = new PageProfilProspect(parent, prospectsVM, prospectVM);
                parent.Navigate(page);
            }
        }

        /// <summary>
        /// Permet d'empêcher la possibilité de double clic sur les coches pour afficher la page profil
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CheckBox_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Marquer l'événement comme géré pour empêcher sa propagation
            e.Handled = true;
        }

        private async void SuppressionProspect_Button(object sender, RoutedEventArgs e)
        {

            MettreaJourStyleBtnConversation();
            if (DataGridProspects.Items.Cast<ProspectVM>().Any(p => p.EstSelectionne))
            {
                MessageBoxResult result = MessageBox.Show(new MessageBoxInfo

                {
                    Message = "Voulez-vous vraiment supprimer définitivement ces prospects ?",
                    Caption = "Confirmation",
                    Button = MessageBoxButton.YesNo,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.AskGeometry,
                    StyleKey = "MessageBoxCustom"
                });
                if (result == MessageBoxResult.No)
                {
                    return; //on annule la suppression
                }
                else
                {
                    bool res = await prospectsVM.SupprimerListProspects();
                    if (res)
                    {
                        SupprimerButton.Style = (Style)Resources["BoutonSupprimer"];

                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = "Tous les prospects ont été supprimés avec succès.",
                            Caption = "Succès",
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.SuccessBrush,
                            IconKey = ResourceToken.SuccessGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                        if (TousCocheButton.IsChecked.HasValue && TousCocheButton.IsChecked.Value)
                        {
                            TousCocheButton.IsChecked = false;
                        }
                    }
                    else
                    {
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = "Erreur lors de la suppression des prospects.",
                            Caption = "Erreur",
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.AccentBrush,
                            IconKey = ResourceToken.ErrorGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                    }
                }
            }

            
        }

        private void DataGridProspects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            prospectVMSelected = (ProspectVM)DataGridProspects.SelectedItem;
            if (prospectVMSelected != null)
            {
                if (prospectVMSelected.statut == Statut.LISTE_NOIRE)
                {
                    listeNoireMenuItem.Visibility = Visibility.Collapsed;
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



        private void MettreaJourStyleBtnConversation()
        {
            // Vérifiez si au moins un prospect est sélectionné dans la grille
            bool auMoinsUnSelectionne = prospectsVM.listeProspects.Any(prospect => prospect.EstSelectionne);

            if(auMoinsUnSelectionne) DemarcheBouton.IsEnabled = auMoinsUnSelectionne;
            else DemarcheBouton.IsEnabled = false;


        }

        /// <summary>
        /// Rafraîchit le tri du DataGrid
        /// </summary>
        private void RefreshDataGridSorting()
        {
            // Récupère la colonne actuellement triée
            var currentSortDescription = DataGridProspects.Items.SortDescriptions.FirstOrDefault();
            if (currentSortDescription != null)
            {
                // Réapplique le tri
                DataGridProspects.Items.SortDescriptions.Clear();
                DataGridProspects.Items.SortDescriptions.Add(new SortDescription(
                    currentSortDescription.PropertyName,
                    currentSortDescription.Direction));

                // Force la mise à jour de l'affichage
                DataGridProspects.Items.Refresh();
            }
        }

        private void ModifierProspect_Click(object sender, RoutedEventArgs e)
        {
            // Get the selected ProspectVM
            if (DataGridProspects.SelectedItem is ProspectVM prospectVM)
            {
                FenetreModificationProspect fenetreModificationProspect = new FenetreModificationProspect(prospectsVM, prospectVM);
                fenetreModificationProspect.ShowDialog();
            }
        }

        private async void ListeNoireProspect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DataGridProspects.SelectedItem is ProspectVM prospectVM)
                {
                    var result = MessageBox.Show("Voulez-vous vraiment ajouter ce prospect à la liste noire ? \n" +
                        "Cela implique que vous n'aurez plus de données sur ce prospect.\n" +
                        "Vous ne pourrez plus le contacter de nouveau.",
                        "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes && prospectVM.statut != Statut.LISTE_NOIRE)
                    {
                        ApiReponse apiReponse = await prospectsVM.AjouterListeNoireProspect(prospectVM);
                        switch (apiReponse.Success)
                        {
                            case 0:
                                MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = apiReponse.Message,
                                    Caption = "Succès",
                                    Button = MessageBoxButton.OK,
                                    IconBrushKey = ResourceToken.SuccessBrush,
                                    IconKey = ResourceToken.SuccessGeometry,
                                    StyleKey = "MessageBoxCustom"
                                }); break;
                            default:
                                MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = apiReponse.Message,
                                    Caption = "Erreur",
                                    Button = MessageBoxButton.OK,
                                    IconBrushKey = ResourceToken.AccentBrush,
                                    IconKey = ResourceToken.ErrorGeometry,
                                    StyleKey = "MessageBoxCustom"
                                }); break;
                        }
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
        }

        private async void SupprimerProspect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // confirmation par l'utilisateur
                MessageBoxResult result = MessageBox.Show(new MessageBoxInfo
                {
                    Message = "Voulez-vous vraiment supprimer définitivement ce prospect ?",
                    Caption = "Confirmation",
                    Button = MessageBoxButton.YesNo,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.AskGeometry,
                    StyleKey = "MessageBoxCustom"
                });

                if (result == MessageBoxResult.No)
                {
                    return; // on annule la suppression
                }
                else
                {
                    bool res = await prospectsVM.SupprimerProspect(prospectVMSelected);
                    if (res)
                    {
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = "Prospect supprimé avec succès.",
                            Caption = "Succès",
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.SuccessBrush,
                            IconKey = ResourceToken.SuccessGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                    }
                    else
                    {
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = "Erreur lors de la suppression du prospect.",
                            Caption = "Erreur",
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.AccentBrush,
                            IconKey = ResourceToken.ErrorGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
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

            await this.prospectsVM.RechercherProspect(TextBoxRecherche.Text);
        }


        private async void Click_Reinit(object sender, RoutedEventArgs e)
        {
            this.Filtres.sourcesFiltrees = new List<string>();
            this.Filtres.dateDebut = null;
            this.Filtres.dateFin = null;
            this.Filtres.voirSansListeNoire = true;
            this.Filtres.voirListeNoire = false;


            // Réinitialiser les statuts
            this.Filtres.StatutsFiltrees = new List<Statut>();

            await prospectsVM.SetProspects();

            RendreVisibleCompteurFiltre(sender, e);
        }


        private void HeaderCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            SetAllItemsSelection(true);
        }
        private void TousCocheButton_Click(object sender, RoutedEventArgs e)
        {
            if (TousCocheButton.IsChecked.HasValue)
            {
                SetAllItemsSelection(TousCocheButton.IsChecked.Value);
                if (!TousCocheButton.IsChecked.Value)
                {
                    SupprimerButton.Style = (Style)Resources["BoutonSupprimer"];
                }
            }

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
            MessageBoxResult result = MessageBox.Show(new MessageBoxInfo
            {
                Message = message,
                Caption = titre,
                Button = MessageBoxButton.YesNo,
                IconBrushKey = ResourceToken.AccentBrush,
                IconKey = ResourceToken.AskGeometry,
                StyleKey = "MessageBoxCustom"
            });

            // Si l'utilisateur clique sur Oui, retourner true, sinon false
            return result == MessageBoxResult.Yes;
        }

        /// <summary>
        /// Méthode appelée lors du clic sur le bouton "Filtrer"
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement</param>
        private void Filtrer_Click(object sender, RoutedEventArgs e)
        {
            _fenetreFiltrer = new VueFiltrerProspect(prospectsVM, filtres);
            FilterPanel.Child = _fenetreFiltrer;
            _fenetreFiltrer.lancerRechercheButton.Click += ApplyFilters_Click;
            _fenetreFiltrer.lancerRechercheButton.Click += RendreVisibleCompteurFiltre;

            Overlay.Visibility = Visibility.Visible;
            FilterPanel.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Permet d'afficher ou masquer le nombre de filtres (s'affiche si nbfiltres > 0)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RendreVisibleCompteurFiltre(object sender, RoutedEventArgs e)
        {
            if (filtres.NbFiltres <= 0)
            {
                compteurFiltres.Visibility = Visibility.Collapsed;
            }
            else
            {
                compteurFiltres.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Méthode appelée lors du clic sur le bouton "Appliquer les filtres"
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les arguments de l'événement</param>
        private void ApplyFilters_Click(object sender, RoutedEventArgs e)
        {
            //nbFiltres.Text = filtres.NbFiltres.ToString();
            Overlay.Visibility = Visibility.Collapsed;
            FilterPanel.Visibility = Visibility.Collapsed;
        }

        private void SelectionCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            SupprimerButton.Style = (Style)Resources["BoutonSupprimerOk"];

            MettreaJourStyleBtnConversation();
        }

        private void SelectionCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (TousCocheButton.IsChecked.HasValue)
            {
                if (TousCocheButton.IsChecked.Value)
                {
                    TousCocheButton.IsChecked = false;
                }
            }

            if (DataGridProspects.Items.Cast<ProspectVM>().Any(p => p.EstSelectionne))
            {
                return;
            }
            MettreaJourStyleBtnConversation();
            SupprimerButton.Style = (Style)Resources["BoutonSupprimer"];
        }

        private void DemarcherProspect_Button(object sender, RoutedEventArgs e)
        {
            PageDeclencherCampagne page = new PageDeclencherCampagne(parent, prospectsVM);
            parent.Navigate(page);
        }
    }
}
