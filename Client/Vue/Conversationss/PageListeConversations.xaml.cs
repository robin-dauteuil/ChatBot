using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using Client.Model;
using Client.Vue.Prospectss;
using Client.VueModel.Prospectss;
using Client.Exceptions;
using Client.Model.Prospectss;
using HandyControl.Data;
using MessageBox = HandyControl.Controls.MessageBox;


namespace Client.Vue.Conversationss
{
    /// <summary>
    /// Logique d'interaction pour PageListeConversations.xaml
    /// </summary>
    public partial class PageListeConversations : Page
    {
        private ProspectsVM prospectsVM;
        private ProspectVM _prospectVMSelectionne;
        private Frame parent;

        public ProspectVM prospectVMSelectionne
        {
            get => _prospectVMSelectionne;
            set => _prospectVMSelectionne = value;
        }
        public PageListeConversations(Frame frame, ProspectsVM prospectsVM, ProspectVM prospectVMSelectionne = null)
        {
            InitializeComponent();

            this.parent = frame;
            this.prospectsVM = prospectsVM;
            this.prospectsVM.PropertyChanged += ProspectsVM_PropertyChanged;
            this._prospectVMSelectionne = prospectVMSelectionne;
            Loaded += async (sender, e) => await onLoadWindow();
            FenetrePrincipale window = (FenetrePrincipale)Application.Current.MainWindow;
            if (window.conversationsMenu.IsSelected == false && window.accueilMenu.IsSelected)
            {
                window.menuSelectedItem(window.conversationsMenu);
                window.accueilMenu.IsSelected = false;
                window.PreviousSelectedItem = window.conversationsMenu;
            }


        }

        public async Task onLoadWindow()
        {

            // Récupérer la liste des modèles des prospects
            List<Prospect> prospectList = this.prospectsVM.listProspectComplete.Select(p => p.model).ToList();

            // Charger les conversations en cours pour chaque prospect
            await this.prospectsVM.RecupererProspectsAvecConversationEnCours(prospectList);
            await this.prospectsVM.ChargerConversationsPourTousProspects();

            // Définir le contexte de données après le chargement complet

            ListBoxProspects.SelectedItem = null;
            ContentFrame.Content = null;
            UpdateNoProspectNoConversationTextVisibility();
            if (_prospectVMSelectionne != null)
            {
                // Sélectionner le prospect dans la ListBox
                ListBoxProspects.SelectedItem = _prospectVMSelectionne;
                ProspectSelectionne(_prospectVMSelectionne);
                // Forcer la mise à jour de l'interface
                ListBoxProspects.UpdateLayout();

                
            }
            DataContext = this;
        }


        /// <summary>
        /// Met à jour la liste des prospects à chaque modification de celle-ci
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ProspectsVM_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "listeProspects")
            {
                this.MAJProspects();
            }
        }

        private void UpdateNoProspectNoConversationTextVisibility()
        {
            if (prospectsVM.listProspectComplete.Any() == false)
            {
                TexteAucunProspect.Visibility = Visibility.Visible;
            }

            if (ListBoxProspects.SelectedItem == null)
            {
                TextePasDeConversation.Visibility = Visibility.Visible;
            }
        }

        private void ListBoxProspects_MouseClick(object sender, SelectionChangedEventArgs e)
        {
            if (ListBoxProspects.SelectedItem is ProspectVM selectedProspect)
            {
                ProspectSelectionne(selectedProspect);
            }
        }

        /// <summary>
        /// permet d'ouvrir la conversation du prospect selectionne
        /// </summary>
        /// <param name="prospectVM"></param>
        public void ProspectSelectionne(ProspectVM prospectVM)
        {
            ///rajouter la logique pour ouvrir le frame de la conversation du selectedProspect
            ContentFrame.Navigate(new VueConversationProspect(prospectVM));
            TextePasDeConversation.Visibility = Visibility.Collapsed;
            prospectVM.EstSelectionne = true;
            ListBoxProspects.SelectedItem = prospectVM;
        }

        /// <summary>
        /// Met à jour l'affichage de la liste des prospects dans le listbox
        /// </summary>
        private void MAJProspects()
        {
            this.ListBoxProspects.Items.Clear();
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
                this.ListBoxProspects.Items.Add(prospect);
            }
        }
    }
}

