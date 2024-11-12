using Client.Model;
using Client.Vue;
using Client.VueModel;
using HandyControl.Controls;
using Model;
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

namespace Client.Vue
{
    /// <summary>
    /// Interaction logic for FenetrePrincipale.xaml
    /// </summary>
    public partial class FenetrePrincipale : System.Windows.Window
    {

        private ProspectsVM prospectsVM = new ProspectsVM(new Model.Prospects());
        public FenetrePrincipale()
        {
            InitializeComponent();

            Loaded += OnMainWindowLoaded;
        }

        private async void OnMainWindowLoaded(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new PagePrincipale(ContentFrame));
        }

        private void SideMenuSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0)
            {
                var selectedItem = e.AddedItems[0] as SideMenuItem;

                if (selectedItem != null)
                {
                    switch (selectedItem.Header.ToString())
                    {

                        /*case "Accueil":
                            ContentFrame.Navigate();
                            break;                */
                        case "Prospects":
                            ContentFrame.Navigate(new PagePrincipale(ContentFrame));
                            break;
                        /*case "Scénarios":
                            ContentFrame.Navigate();
                            break;
                        case "Conversations":
                            ContentFrame.Navigate();
                            break;
                        case "Paramètres":
                            ContentFrame.Navigate();
                            break;  */
                        default:
                            break;
                    }
                }
            }
        }
    }
}
