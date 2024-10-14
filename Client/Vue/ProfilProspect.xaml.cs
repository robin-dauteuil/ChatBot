using Client.VueModel;
using System.Windows;
using System.Windows.Controls;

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
            DataContext = new ProfilProspectVM(parent, prospectVM);

            InitializeComponent();
            this.parent = parent;
            this.prospectsVM = prospectsVM;
            this.prospectVM = prospectVM;
        }

        private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            //navigation vers page d'edit
            FenetreModificationProspect fenetreModificationProspect = new FenetreModificationProspect(prospectsVM, prospectVM);
            fenetreModificationProspect.ShowDialog();
            ProfilProspect page = new ProfilProspect(parent, prospectsVM, prospectVM);
            parent.Navigate(page);
            
        }

        private void ReturnButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            PagePrincipale page = new PagePrincipale(parent);
            parent.Navigate(page);
        }
    }
}
