using Client.Services;
using Client.VueModel.Prospectss;
using System.Windows;
using System.Windows.Controls;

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

        /// <summary>
        /// Crée une instance de <see cref="VueProfilProspect"/>.
        /// </summary>
        /// <param name="mainFrame">frame parente</param>
        /// <param name="prospectsVM">liste des prospects</param>
        /// <param name="prospectVM">prospect affiché</param>
        public VueProfilProspect(Frame mainFrame, ProspectsVM prospectsVM, ProspectVM prospectVM)
        {
            InitializeComponent();
            VueProfilProspectVM vm = new VueProfilProspectVM(prospectVM);
            this.DataContext = vm;

            this.mainFrame = mainFrame;
            this.prospectsVM = prospectsVM;
            this.prospectVM = prospectVM;
            this.Loaded+= async (sender,e) => await vm.ChargerConversations(SelectionCampagne, ConversationPanel);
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
