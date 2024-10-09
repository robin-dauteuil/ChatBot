using Client.Model;
using Client.VueModel;
using Model;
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

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour PagePrincipale.xaml
    /// </summary>
    public partial class PagePrincipale : Page
    {

        ProspectsVM prospectsVM = new ProspectsVM(new Prospects());

        ProspectVM prospectSelectionne;
        public PagePrincipale()
        {
            InitializeComponent();

            this.Loaded += PagePrincipale_Loaded;
        }

        // Méthode qui se déclenche lorsque la page est chargée
        private void PagePrincipale_Loaded(object sender, RoutedEventArgs e)
        {
            // Créer une liste de prospects (par exemple)
            List<ProspectVM> prospects = new List<ProspectVM>()
            {
                new  ProspectVM(new Prospect(0, "Dupont", "Jean", "0123456789", DateTime.Now.AddDays(-10))),
                new  ProspectVM(new Prospect(1, "Durand", "Sophie", "0987654321", DateTime.Now.AddDays(-5))),
                new  ProspectVM(new Prospect(2, "Martin", "Pierre", "0654321987", DateTime.Now.AddDays(-2))),
                new  ProspectVM(new Prospect(3, "Bernard", "Claire", "0612345678", DateTime.Now.AddDays(-15))),
                new  ProspectVM(new Prospect(4, "Roux", "Marc", "0634567890", DateTime.Now.AddDays(-20))),
                new  ProspectVM(new Prospect(5, "Leclerc", "Lucie", "0789456123", DateTime.Now.AddDays(-7))),
                new  ProspectVM(new Prospect(6, "Moreau", "Paul", "0623456789", DateTime.Now.AddDays(-30))),
                new  ProspectVM(new Prospect(7, "Lefevre", "Julie", "0745123487", DateTime.Now.AddDays(-25))),
                new  ProspectVM(new Prospect(8, "Giraud", "Vincent", "0756231987", DateTime.Now.AddDays(-18))),
                new  ProspectVM(new Prospect(9, "Petit", "Camille", "0765432198", DateTime.Now.AddDays(-3)))
            };

            // Assigner la liste de prospects au DataGrid
            DataGridProspects.ItemsSource = prospects;
        }

        private void DataGridProspects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Récupérer le DataGrid
            DataGrid dataGrid = sender as DataGrid;

            if (dataGrid != null && dataGrid.SelectedItem is ProspectVM selectedProspect)
            {
                prospectSelectionne = selectedProspect;
                // Mettre à jour la sélection dans le ViewModel ou traiter la sélection
                //MessageBox.Show($"Prospect sélectionné : {selectedProspect.nom} {selectedProspect.prenom}", "Sélection modifiée", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Propriété de sélection pour le DataGrid
        public ProspectVM ProspectSelectionne
        {
            get => prospectSelectionne;
            set
            {
                if (prospectSelectionne != value)
                {
                    prospectSelectionne = value;
                    //OnPropertyChanged(nameof(ProspectSelectionne));
                }
            }
        }

        private void Supprimer_Click(object sender, RoutedEventArgs e)
        {
            this.prospectsVM.SupprimerProspect(ProspectSelectionne);
        }
    }
}
