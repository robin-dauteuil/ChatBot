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
using Client.Exceptions;
using Client.Model.Prospectss;
using Client.VueModel;
using Client.VueModel.Prospectss;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour PageAccueil.xaml
    /// </summary>
    public partial class PageAccueil : Page
    {
        private Frame parent;
        private ProspectsVM prospectsVM;

        public PageAccueil(Frame frame)
        {
            InitializeComponent();

            this.parent = frame;
            // Récupération des prospects depuis le serveur
            this.prospectsVM = new ProspectsVM(new Prospects());
            this.prospectsVM.PropertyChanged += prospectsVM_PropertyChanged;
            this.prospectsVM.SetProspects();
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
                this.MAJProspects();
            }
        }

        /// <summary>
        /// Met à jour l'affichage de la liste des prospects dans le datagrid
        /// </summary>
        private void MAJProspects()
        {
            this.ListBoxAccueil.Items.Clear();
            IEnumerable<ProspectVM> listProspects = new List<ProspectVM>();

            try
            {
                listProspects = this.prospectsVM.listeProspects;
            }
            catch (ExceptionReseau ex)
            {
                MessageBox.Show(ex.Message, "Erreur réseau", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            foreach (ProspectVM prospect in listProspects)
            {
                this.ListBoxAccueil.Items.Add(prospect);
            }
        }
    }
}
