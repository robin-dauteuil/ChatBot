using Client.Model.Prospectss;
using Client.VueModel.Conversationss;
using Client.VueModel.Prospectss;
using System.Windows;
using System.Windows.Controls;


namespace Client.Vue.Conversationss
{
    /// <summary>
    /// Logique d'interaction pour PageListeConversations.xaml
    /// </summary>
    public partial class PageListeConversations : Page
    {
        private PageListeConversationsVM vm;
        private ProspectsVM _prospectsVM;
        private Frame parent;

        public PageListeConversations(Frame frame, ProspectsVM prospectsVM, ProspectVM prospectVMSelectionne = null)
        {
            InitializeComponent();

            this.vm = new PageListeConversationsVM(prospectsVM);
            if(prospectVMSelectionne != null)
                vm.prospectVMSelectionne = prospectVMSelectionne;
            this.DataContext = vm;

            this.parent = frame;
            this._prospectsVM = prospectsVM;

            Loaded += async (sender, e) => await onLoadWindow();
            FenetrePrincipale window = (FenetrePrincipale)Application.Current.MainWindow;
            if (window.conversationsMenu.IsSelected == false && window.accueilMenu.IsSelected)
            {
                window.menuSelectedItem(window.conversationsMenu);
                window.accueilMenu.IsSelected = false;
                window.PreviousSelectedItem = window.conversationsMenu;
            }


        }

        /// <summary>
        /// Chargement de la fenêtre
        /// </summary>
        public async Task onLoadWindow()
        {

            // Récupérer la liste des modèles des prospects
            List<Prospect> prospectList = this._prospectsVM.listProspectComplete.Select(p => p.model).ToList();

            // Charger les conversations en cours pour chaque prospect
            await this._prospectsVM.RecupererProspectsAvecConversationEnCours(prospectList);
            await this._prospectsVM.ChargerConversationsPourTousProspects();

            ContentFrame.Content = null;
            UpdateNoProspectNoConversationTextVisibility();
            if(vm.prospectVMSelectionne != null)
            {
                ListBoxProspects.Focus();
                vm.ProspectSelectionne(ContentFrame, vm.prospectVMSelectionne);
            }
        }


        private void UpdateNoProspectNoConversationTextVisibility()
        {
            if (_prospectsVM.listProspectComplete.Any() == false)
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
                TextePasDeConversation.Visibility = Visibility.Collapsed;
                vm.ProspectSelectionne(ContentFrame, selectedProspect);
            }
        }

        

    }
}

