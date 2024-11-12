using Client.VueModel;
using System.Windows;
using System.Windows.Controls;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour ProfilProspect.xaml
    /// </summary>
    public partial class PageProfilProspect : Page
    {
        private ProspectsVM prospectsVM;
        private ProspectVM prospectVM;
        private Frame mainFrame;

        public PageProfilProspect(Frame mainFrame, ProspectsVM prospectsVM, ProspectVM prospectVM)
        {
            InitializeComponent();
            this.mainFrame = mainFrame;
            this.prospectsVM = prospectsVM;
            this.prospectVM = prospectVM;

            this.Body.Navigate(new ProfilProspect(mainFrame, prospectsVM, prospectVM));
        }

        private void ReturnButton_Click(object sender, RoutedEventArgs e)
        {
            PagePrincipale page = new PagePrincipale(mainFrame);
            mainFrame.Navigate(page);
        }
    }
}
