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
    public partial class ProfilProspect : Page
    {
        private ProspectsVM prospectsVM;
        private ProspectVM prospectVM;
        private Frame parent;

        public ProfilProspect(Frame parent, ProspectsVM prospectsVM, ProspectVM prospectVM)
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
            ProfilProspect page = new ProfilProspect(parent, prospectsVM, prospectVM);
            parent.Navigate(page);
        }

        private void ReturnButton_Click(object sender, RoutedEventArgs e)
        {
            PagePrincipale page = new PagePrincipale(parent);
            parent.Navigate(page);
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            ServiceImpression.Imprimer(CarteProfil, "Profil prospect");
            ProfilProspect page = new ProfilProspect(parent, prospectsVM, prospectVM);
            parent.Navigate(page);
        }
    }
}
