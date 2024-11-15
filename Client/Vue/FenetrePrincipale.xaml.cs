using Client.Model;
using Client.Vue;
using Client.Vue.Scenarios;
using Client.VueModel;
using HandyControl.Controls;
using HandyControl.Data;
using Model;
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
        private ProspectsVM prospectsVM = new ProspectsVM(new Model.Prospects());
        public FenetrePrincipale()
        {
            InitializeComponent();
            Loaded += OnMainWindowLoaded;
        }

        private async void OnMainWindowLoaded(object sender, RoutedEventArgs e)
        {
            accueilMenu.IsSelected = true;
            accueilMenu.FontSize = 15;
            _previousSelectedItem = accueilMenu;
            ContentFrame.Navigate(new PagePrincipale(ContentFrame));
        }

        private void SideMenuSelectionChanged(object sender, FunctionEventArgs<object> e)
        {
            if (e.Info is SideMenuItem selectedItem)
            {
                if (_previousSelectedItem != null)
                {
                    _previousSelectedItem.FontSize = 12; 
                }
                selectedItem.FontSize = 15;
                _previousSelectedItem = selectedItem;

                switch (selectedItem.Header.ToString())
                {
                    /*case "Accueil":
                        ContentFrame.Navigate();
                        break;*/
                    case "Prospects":
                        ContentFrame.Navigate(new PagePrincipale(ContentFrame));
                        break;
                    /*case "Conversations":
                        ContentFrame.Navigate();
                        break;*/
                    case "Scénarios":
                        ContentFrame.Navigate(new PageCreationScenario(ContentFrame));
                        break;
                    /*case "Paramètres":
                        ContentFrame.Navigate();
                        break;  */
                    default:
                        break;
                }
            }
            
        } 
    }
}
