using Client.Model;
using Client.Model.Prospectss;
using Client.Model.Scenarioss;
using Client.Vue;
using Client.Vue.Conversationss;
using Client.Vue.Paramètres;
using Client.Vue.Prospectss;
using Client.Vue.Scenarioss;
using Client.VueModel.Prospectss;
using Client.VueModel.Scenarioss;
using HandyControl.Controls;
using HandyControl.Data;
using System.DirectoryServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit.Primitives;

namespace Client.Vue
{
    /// <summary>
    /// Interaction logic for FenetrePrincipale.xaml
    /// </summary>
    public partial class FenetrePrincipale : System.Windows.Window
    {
        private SideMenuItem _previousSelectedItem;
        public ProspectsVM ProspectsVM { get; }
        public ProspectsVM ProspectAvecConversationsVM { get; }
        public ScenariosVM ScenariosVM { get; }

        public FenetrePrincipale()
        {
            InitializeComponent();
            Loaded += OnMainWindowLoaded;

            ProspectsVM = new ProspectsVM(new Prospects());
            ScenariosVM = new ScenariosVM(new Scenarios());
            ProspectAvecConversationsVM = ProspectsVM;
            this.Loaded += async(sender, e) => await ProspectAvecConversationsVM.RecupererProspectsAvecConversationEnCours(ProspectsVM.listProspectComplete.Select(model => model.model).ToList());
            //this.Loaded += async (sender, e) => await ProspectAvecConversationsVM.ChargerConversationsPourTousProspects();
            ProspectsVM?.SetProspects();
            ScenariosVM?.SetScenarios();
        }

        private void OnMainWindowLoaded(object sender, RoutedEventArgs e)
        {
            menuSelectedItem(accueilMenu);
            ContentFrame.Navigate(new PageAccueil(ContentFrame));
        }

        /// <summary>
        /// Permet de changer les proportions/couleurs des différents items du menu lors de sa sélection.
        /// </summary>
        /// <param name="item"></param>
        private void menuSelectedItem(SideMenuItem item)
        {
            if (_previousSelectedItem != null)
            {
                _previousSelectedItem.FontSize = 12;
                // Réduire l'icône précédente si nécessaire
                if (_previousSelectedItem.Icon is Image previousIcon)
                {
                    previousIcon.Width = 25;
                    previousIcon.Height = 25;
                    previousIcon.Source = new BitmapImage(new Uri("pack://application:,,,/Ressources/iconeNavigationMenu/icone" + _previousSelectedItem.Header + ".png"));
                    _previousSelectedItem.Foreground = new SolidColorBrush(Colors.Black);
                }
            }

            item.IsSelected = true;
            item.FontSize = 14;
            _previousSelectedItem = item;
            if (item.Icon is Image selectedIcon)
            {
                selectedIcon.Width = 30;
                selectedIcon.Height = 30;
                selectedIcon.Source = new BitmapImage(new Uri("pack://application:,,,/Ressources/iconeNavigationMenu/icone" + _previousSelectedItem.Header + "Bleu.png"));
            }
            _previousSelectedItem.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0070c0"));
        }

        private void SideMenuSelectionChanged(object sender, FunctionEventArgs<object> e)
        {
            if (e.Info is SideMenuItem selectedItem)
            {
                menuSelectedItem(selectedItem);

                switch (selectedItem.Header.ToString())
                {
                    case "Accueil":
                        ContentFrame.Navigate(new PageAccueil(ContentFrame));
                        break;
                    case "Prospects":
                        ContentFrame.Navigate(new PageListeProspects(ContentFrame, ProspectsVM));
                        break;
                    case "Scénarios":
                        ContentFrame.Navigate(new PageListeScenarios(ContentFrame, ScenariosVM));
                        break;
                    case "Conversations":
                        ContentFrame.Navigate(new PageListeConversations(ContentFrame, ProspectAvecConversationsVM));
                        break;
                    case "Paramètres":
                        ContentFrame.Navigate(new PageParametre(ContentFrame));
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
