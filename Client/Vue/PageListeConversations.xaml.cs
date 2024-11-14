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
using Client.VueModel;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour PageListeConversations.xaml
    /// </summary>
    public partial class PageListeConversations : Page
    {
        public ProspectsVM ProspectsVM { get; }  // Propriété pour le DataContext
        private Frame parent;
        public PageListeConversations(Frame frame)
        {
            InitializeComponent();
            this.parent = frame;
            ProspectsVM = new ProspectsVM(new Model.Prospects());

            // Initialisation de la liste des prospects pour test
            ProspectsVM.SetProspects();

            DataContext = this;  // Définir le contexte de données sur cette page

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
            // Affiche ou cache le texte "Aucun prospect"
            TexteAucunProspect.Visibility = ProspectsVM.listeProspects.Any() ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ListBoxProspects_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ListBoxProspects.SelectedItem is ProspectVM selectedProspect)
            {
                // Logique pour naviguer vers la page de détails d'un prospect (non implémentée ici)
                var pageProfil = new PageProfilProspect(parent, ProspectsVM, selectedProspect);
                ContentFrame.Navigate(pageProfil);
            }
        }
    }
}

