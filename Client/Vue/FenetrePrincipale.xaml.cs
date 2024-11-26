using Client.Model;
using Client.Model.Prospectss;
using Client.Vue;
using Client.Vue.Conversationss;
using Client.Vue.Paramètres;
using Client.Vue.Prospectss;
using Client.Vue.Scenarios;
using Client.Vue.Scenarioss;
using Client.VueModel.Prospectss;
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

        public FenetrePrincipale()
        {
            InitializeComponent();
            Loaded += OnMainWindowLoaded;

            ProspectsVM = new ProspectsVM(new Prospects());
            ProspectsVM?.SetProspects();
        }

        private void OnMainWindowLoaded(object sender, RoutedEventArgs e)
        {
            accueilMenu.IsSelected = true;
            accueilMenu.FontSize = 15;
            _previousSelectedItem = accueilMenu;
            if (_previousSelectedItem.Icon is Image selectedIcon)
            {
                selectedIcon.Width = 30;
                selectedIcon.Height = 30;
                selectedIcon.Source = new BitmapImage(new Uri("pack://application:,,,/Ressources/iconeNavigationMenu/icone" + _previousSelectedItem.Header + "Bleu.png"));
            }
            _previousSelectedItem.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0070c0"));
            ContentFrame.Navigate(new PageListeProspects(ContentFrame));
        }

        private void SideMenuSelectionChanged(object sender, FunctionEventArgs<object> e)
        {
            if (e.Info is SideMenuItem selectedItem)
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
                selectedItem.FontSize = 15;

                if (selectedItem.Icon is Image selectedIcon)
                {
                    selectedIcon.Width = 30; 
                    selectedIcon.Height = 30;
                    selectedIcon.Source = new BitmapImage(new Uri("pack://application:,,,/Ressources/iconeNavigationMenu/icone" + selectedItem.Header + "Bleu.png"));
                    selectedItem.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0070c0"));
                }

                _previousSelectedItem = selectedItem;

                switch (selectedItem.Header.ToString())
                {
                    /*case "Accueil":
                        ContentFrame.Navigate();
                        break;*/

                    case "Prospect":
                        ContentFrame.Navigate(new PageListeProspects(ContentFrame));
                        break;
                    case "Scénarios":
                        ContentFrame.Navigate(new PageCreationScenario(ContentFrame));
                        break;
                    case "Conversations":
                        var pageListeConversations = new PageListeConversations(ContentFrame, ProspectsVM);
                        ContentFrame.Navigate(pageListeConversations);
                        pageListeConversations.OnPageNavigated();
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
