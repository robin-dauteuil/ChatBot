using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using Client.Model;
using Client.Vue.Prospectss;
using Client.VueModel.Prospectss;

namespace Client.Vue.Conversationss
{
    /// <summary>
    /// Logique d'interaction pour PageListeConversations.xaml
    /// </summary>
    public partial class PageListeConversations : Page
    {
        public ProspectsVM ProspectsVM { get; }  // Propriété pour le DataContext
        private Frame parent;
        public PageListeConversations(Frame frame, ProspectsVM prospectsVM)
        {
            InitializeComponent();
            this.parent = frame;
            this.ProspectsVM = prospectsVM;

            if (!ProspectsVM.listeProspects.Any())
            {
                ProspectsVM?.SetProspects();
            }
            DataContext = this;
            ListBoxProspects.SelectedItem = null;
            ProspectsVM.PropertyChanged += ProspectsVM_PropertyChanged;
            UpdateNoProspectTextVisibility();
        }

        private void ProspectsVM_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ProspectsVM.listeProspects))
            {
                UpdateNoProspectTextVisibility();
            }
        }

        private void UpdateNoProspectTextVisibility()
        {
            TexteAucunProspect.Visibility = ProspectsVM.listeProspects.Any() ? Visibility.Collapsed : Visibility.Visible;
            if (ListBoxProspects.SelectedItem == null)
            {
                TextePasDeConversation.Visibility = Visibility.Visible;
            }
        }

        private void ListBoxProspects_MouseClick(object sender, SelectionChangedEventArgs e)
        {
            if (ListBoxProspects.SelectedItem is ProspectVM selectedProspect)
            {
                ///rajouter la logique pour ouvrir le frame de la conversation du selectedProspect
                TextePasDeConversation.Visibility = Visibility.Collapsed;
                ContentFrame.Navigate(new VueConversationProspect());
            }
        }

        // Cette méthode se déclenche lors de la navigation sur la page
        public void OnPageNavigated()
        {
            ProspectsVM?.SetProspects();
            UpdateNoProspectTextVisibility();
        }
    }
}

