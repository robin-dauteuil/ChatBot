using Client.Vue;
using Client.VueModel;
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

        private ProspectsVM prospectsVM = new ProspectsVM(new Model.Prospects());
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
            PageImporterProspects f = new PageImporterProspects(prospectsVM);
            ContentFrame.Navigate(f);
        }
    }
}