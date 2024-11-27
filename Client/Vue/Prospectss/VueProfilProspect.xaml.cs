using Client.Services;
using Client.VueModel.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Client.Vue.Prospectss
{
    /// <summary>
    /// Logique d'interaction pour ProfilProspect.xaml
    /// </summary>
    public partial class VueProfilProspect : UserControl
    {
        private readonly Frame mainFrame;
        private readonly ProspectsVM prospectsVM;
        private readonly ProspectVM prospectVM;

        public VueProfilProspect(Frame mainFrame, ProspectsVM prospectsVM, ProspectVM prospectVM)
        {
            InitializeComponent();

            this.DataContext = new ProfilProspectVM(prospectVM);

            this.mainFrame = mainFrame;
            this.prospectsVM = prospectsVM;
            this.prospectVM = prospectVM;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            FenetreModificationProspect fenetreModificationProspect = new FenetreModificationProspect(prospectsVM, prospectVM);
            fenetreModificationProspect.ShowDialog();
            PageProfilProspect page = new PageProfilProspect(mainFrame, prospectsVM, prospectVM);
            mainFrame.Navigate(page);
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            ServiceImpression.Imprimer(CarteProfil, "Profil prospect");
            PageProfilProspect page = new PageProfilProspect(mainFrame, prospectsVM, prospectVM);
            mainFrame.Navigate(page);
        }

    }
}
