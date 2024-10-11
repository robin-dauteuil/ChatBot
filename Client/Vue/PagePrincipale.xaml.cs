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
        private Prospects prospects;
        private ProspectsVM prospectsVM;

        public PagePrincipale()
        {
            InitializeComponent();

            this.Loaded += PagePrincipale_Loaded;
        }

        // Méthode qui se déclenche lorsque la page est chargée
        private void PagePrincipale_Loaded(object sender, RoutedEventArgs e)
        {
            this.prospects = new Prospects();
            this.prospectsVM = new ProspectsVM(this.prospects);
            List<Prospect> prospects = new List<Prospect>()
            {
                new Prospect(0, "Dupont", "Jean", "0123456789", DateTime.Now.AddDays(-10)),
                new Prospect(1, "Durand", "Sophie", "0987654321", DateTime.Now.AddDays(-5)),
                new Prospect(2, "Martin", "Pierre", "0654321987", DateTime.Now.AddDays(-2)),
                new Prospect(3, "Bernard", "Claire", "0612345678", DateTime.Now.AddDays(-15)),
                new Prospect(4, "Roux", "Marc", "0634567890", DateTime.Now.AddDays(-20)),
                new Prospect(5, "Leclerc", "Lucie", "0789456123", DateTime.Now.AddDays(-7)),
                new Prospect(6, "Moreau", "Paul", "0623456789", DateTime.Now.AddDays(-30)),
                new Prospect(7, "Lefevre", "Julie", "0745123487", DateTime.Now.AddDays(-25)),
                new Prospect(8, "Giraud", "Vincent", "0756231987", DateTime.Now.AddDays(-18)),
                new Prospect(9, "Petit", "Camille", "0765432198", DateTime.Now.AddDays(-3))
            };

            // Appeler la méthode SetProspects avec la liste initialisée
            this.prospects.SetProspects(prospects);


            // Créer une liste de prospects (par exemple)
            ;



            // Assigner la liste de prospects au DataGrid
            //DataGridProspects.ItemsSource = prospects;
        }

        private void DataGridProspects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

        private void Click_Filtrer(object sender, RoutedEventArgs e)
        {
            FenetreFiltrerProspect fenetreFiltrer = new FenetreFiltrerProspect(this.prospectsVM);
            fenetreFiltrer.Show();
        }
    }
}
