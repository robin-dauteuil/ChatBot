using Client.Model;
using Client.Vue;
using Client.VueModel;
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
    public partial class FenetrePrincipale : Window
    {
        public FenetrePrincipale()
        {
            InitializeComponent();

            Loaded += OnMainWindowLoaded;
        }

        private async void OnMainWindowLoaded(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new PagePrincipale());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
            Prospect prospect = new Prospect(1,"lhommedieu","noah","0785456254", new DateTime(2004, 07, 20),false,0);

            ProspectVM prospectVM = new ProspectVM(prospect);
            Prospects prospects = new Prospects();
            prospects.AjouterProspect(prospect);
            ProspectsVM prospectsVM = new ProspectsVM(prospects);

            FenetreModificationProspect fenetreModificationProspect = new FenetreModificationProspect(prospectsVM,prospectVM);

            fenetreModificationProspect.Show();
        }
    }
}