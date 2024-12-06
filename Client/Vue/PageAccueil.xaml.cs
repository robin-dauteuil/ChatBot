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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Client.Exceptions;
using Client.Model.Prospectss;
using Client.Vue.Conversationss;
using Client.Vue.Prospectss;
using Client.VueModel;
using Client.VueModel.Prospectss;
using HandyControl.Controls;
using HandyControl.Data;
using Xceed.Wpf.Toolkit.Primitives;
using MessageBox = HandyControl.Controls.MessageBox;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour PageAccueil.xaml
    /// </summary>
    public partial class PageAccueil : Page
    {
        private Frame parent;
        private ProspectsVM prospectsVM;

        public PageAccueil(Frame frame)
        {
            InitializeComponent();

            this.parent = frame;
            // Instanciation et initialisation du ViewModel localement
            this.prospectsVM = new ProspectsVM(new Prospects());
            this.prospectsVM.PropertyChanged += ProspectsVM_PropertyChanged;

            this.Loaded += async (sender, e) =>
            {
                // Récupérer la liste des modèles des prospects
                List<Prospect> prospectList = this.prospectsVM.listProspectComplete.Select(p => p.model).ToList();

                // Charger les conversations en cours pour chaque prospect
                await prospectsVM.RecupererProspectsAvecConversationEnCours(prospectList);
                await prospectsVM.ChargerConversationsPourTousProspects();

                // Définir le contexte de données après le chargement complet
                DataContext = this;
                UpdateNoConversationTextVisibility();

            };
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

        private void UpdateNoConversationTextVisibility()
        {
            if (prospectsVM.listProspectComplete.Any() == false)
            {
                TextePasDeConversation.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Met à jour l'affichage de la liste des prospects dans le listbox
        /// </summary>
        private void MAJProspects()
        {
            this.ListBoxAccueil.Items.Clear();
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
                this.ListBoxAccueil.Items.Add(prospect);
            }
        }

        private void ListBoxAccueil_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListBox listbox && listbox.SelectedItem is ProspectVM prospectVM)
            {
                // Obtenir  la window et le Frame principal
                var mainWindow = Application.Current.MainWindow as FenetrePrincipale; 
                var mainFrame = mainWindow?.ContentFrame;

                if (mainFrame != null)
                {
                    mainFrame.Navigate(new PageListeConversations(mainFrame, prospectsVM));
                }

                mainFrame.Navigated += (s, args) =>
                {
                    if (mainFrame.Content is PageListeConversations pageListeConversations)
                    {
                        pageListeConversations.ProspectSelectionne(prospectVM);
                    }
                };
            }
        }
    }
}
