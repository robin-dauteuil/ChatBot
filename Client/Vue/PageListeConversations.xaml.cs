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
using Client.Model;
using Client.VueModel;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour PageListeConversations.xaml
    /// </summary>
    public partial class PageListeConversations : Page
    {
        private ProspectsVM prospectsVM;
        private Frame parent;
        public ProspectsVM ProspectsVM => prospectsVM;


        public PageListeConversations(Frame parentFrame)
        {
            InitializeComponent();
            this.parent = parentFrame;
            this.prospectsVM = new ProspectsVM(new Model.Prospects());

            this.prospectsVM.PropertyChanged += prospectsVM_PropertyChanged;
            this.prospectsVM.SetProspects(); // Charger la liste des prospects
            DataContext = this;
        }
        /// <summary>
        /// Met à jour la liste des prospects à chaque modification de celle-ci
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void prospectsVM_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "listeProspects")
            {
                // Mise à jour de la visibilité du texte "Aucun prospect" en fonction du nombre d'éléments
                TexteAucunProspect.Visibility = prospectsVM.listeProspects.Any() ? Visibility.Collapsed : Visibility.Visible;
            }
        }
    
        private void ListBoxProspects_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ListBoxProspects.SelectedItem is ProspectVM selectedProspect)
            {
                //// Naviguer vers la page de détail pour le prospect sélectionné
                //var pageProfil = new PageProfilProspect(_parentFrame, _prospectsVM, selectedProspect);
                //_parentFrame.Navigate(pageProfil);
            }
        }
    }
}
