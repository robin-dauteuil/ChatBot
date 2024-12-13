using Client.VueModel.Prospectss;
using System.Windows;
using System.Windows.Controls;

namespace Client.Vue.Prospectss
{
    /// <summary>
    /// Logique d'interaction pour ProfilProspect.xaml
    /// </summary>
    public partial class PageProfilProspect : Page
    {
        private ProspectsVM prospectsVM;
        private ProspectVM prospectVM;
        private Frame mainFrame;


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="PageProfilProspect"/>.
        /// </summary>
        /// <param name="mainFrame">cadre principal de la fenetre</param>
        /// <param name="prospectsVM">ProspectsVM de la page principale</param>
        /// <param name="prospectVM">ProspectVM à afficher</param>
        public PageProfilProspect(Frame mainFrame, ProspectsVM prospectsVM, ProspectVM prospectVM)
        {
            InitializeComponent();
            this.mainFrame = mainFrame;
            this.prospectsVM = prospectsVM;
            this.prospectVM = prospectVM;

            this.Body.Navigate(new VueProfilProspect(mainFrame, prospectsVM, prospectVM));
        }

        private void ReturnButton_Click(object sender, RoutedEventArgs e)
        {
            PageListeProspects page = new PageListeProspects(mainFrame, prospectsVM);
            mainFrame.Navigate(page);
        }

        private void ProfilTabButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.ConversationTabButton.Style == this.Resources["ActiveTabButtonStyle"])
            {
                this.ConversationTabButton.Style = this.Resources["UnactiveTabButtonStyle"] as Style;
                this.ProfilTabButton.Style = this.Resources["ActiveTabButtonStyle"] as Style;
                Grid.SetColumn(this.TabUnderline, 1);
                this.Body.Navigate(new VueProfilProspect(mainFrame, prospectsVM, prospectVM));
            }
        }

        private void ConversationTabButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.ProfilTabButton.Style == this.Resources["ActiveTabButtonStyle"] && this.prospectVM.statut != Model.Prospectss.Statut.NON_CONTACTE)
            {
                this.ProfilTabButton.Style = this.Resources["UnactiveTabButtonStyle"] as Style;
                this.ConversationTabButton.Style = this.Resources["ActiveTabButtonStyle"] as Style;
                Grid.SetColumn(this.TabUnderline, 3);
                this.Body.Navigate(new VueConversationProspect(prospectVM));
            }
        }
    }
}
