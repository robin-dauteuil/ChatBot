using Client.Services;
using Client.VueModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Documents.DocumentStructures;
using System.Windows.Media;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour ProfilProspect.xaml
    /// </summary>
    public partial class PageProfilProspect : Page
    {
        private ProspectsVM prospectsVM;
        private ProspectVM prospectVM;
        private Frame parent;

        public PageProfilProspect(Frame parent, ProspectsVM prospectsVM, ProspectVM prospectVM)
        {
            DataContext = new ProfilProspectVM(prospectVM);

            InitializeComponent();
            this.parent = parent;
            this.prospectsVM = prospectsVM;
            this.prospectVM = prospectVM;

        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            FenetreModificationProspect fenetreModificationProspect = new FenetreModificationProspect(prospectsVM, prospectVM);
            fenetreModificationProspect.ShowDialog();
            PageProfilProspect page = new PageProfilProspect(parent, prospectsVM, prospectVM);
            parent.Navigate(page);
        }

        private void ReturnButton_Click(object sender, RoutedEventArgs e)
        {
            PageListeProspects page = new PageListeProspects(parent);
            parent.Navigate(page);
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            ServiceImpression.Imprimer(CarteProfil, "Profil prospect");
            PageProfilProspect page = new PageProfilProspect(parent, prospectsVM, prospectVM);
            parent.Navigate(page);
        }
    }
}
