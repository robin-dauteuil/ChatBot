using Client.Model.FiltreProspect;
using Client.VueModel;
using HandyControl.Data;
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
using System.Windows.Shapes;
using MessageBox = HandyControl.Controls.MessageBox;


namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour FiltrerProspect.xaml
    /// Ce UserControl permet d'appliquer différents filtres pour affiner la recherche de prospects.
    /// </summary>
    public partial class VueFiltrerProspect : UserControl
    {
        private ProspectsVM vueModel;

        /// <summary>
        /// Constructeur de la classe VueFiltrerProspect.
        /// Initialise les composants de la vue et récupère les sources disponibles.
        /// </summary>
        /// <param name="vueModel">Le ViewModel de la classe ProspectsVM utilisé pour interagir avec les prospects.</param>
        public VueFiltrerProspect(ProspectsVM vueModel)
        {
            InitializeComponent();
            this.vueModel = vueModel;
            this.InitialiserSources();

            // Initialisation par défaut des cases à cocher de filtrage de la liste noire
            VoirListeNoire.IsChecked = false;
            VoirSansListeNoire.IsChecked = true;
        }


        private void btnAjouterSource_Click(object sender, RoutedEventArgs e)
        {
            TransfererSource(listeboxSources, listeSourcesSelectionnees, "sources disponibles");
        }

        
        private async void InitialiserSources()
        {
            List<string> sources = await vueModel.RecupererToutesSources();
            listeboxSources.Items.Clear();
            foreach (string source in sources)
            {
                listeboxSources.Items.Add(source);
            }
        }

        
        private void btnLancerRecherche_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Créer une instance de FiltreProspect et récupérer les valeurs saisies
                FiltresProspects filtre = new FiltresProspects
                {
                    sourcesFiltrees = RecupererSourcesSelectionnees(),
                    dateDebut = dateDebut.SelectedDate,
                    dateFin = dateFin.SelectedDate,
                    voirSansListeNoire = (bool)(VoirSansListeNoire.IsChecked.HasValue ? VoirSansListeNoire.IsChecked : true),
                    voirListeNoire = (bool)(VoirListeNoire.IsChecked.HasValue ? VoirListeNoire.IsChecked : false)
                };

                // Appeler la méthode de filtre avec l'instance de `FiltreProspect`
                this.vueModel.FiltrerProspect(filtre);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = "Erreur de validation des dates.",
                    Caption = "Erreur",
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.ErrorGeometry,
                    StyleKey = "MessageBoxCustom"
                });
            }
        }

        
        private void btnRetirerSource_Click(object sender, RoutedEventArgs e)
        {
            TransfererSource(listeSourcesSelectionnees, listeboxSources, "sources sélectionnées");
        }

        
        private void TransfererSource(ListBox sourceListBox, ListBox targetListBox, string message)
        {
            // Récupérer l'élément sélectionné dans la ListBox source
            var selectedSource = sourceListBox.SelectedItem;

            // Si l'élément est valide et n'existe pas encore dans la ListBox cible
            if (selectedSource != null && !targetListBox.Items.Contains(selectedSource))
            {
                targetListBox.Items.Add(selectedSource);  // Ajouter à la ListBox cible
                sourceListBox.Items.Remove(selectedSource);  // Retirer de la ListBox source
            }
            else
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = $"Veuillez sélectionner une source dans la liste de {message}",
                    Caption = "Source non valide",
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.WarningGeometry,
                    StyleKey = "MessageBoxCustom"
                });
            }
        }

       
        private List<string> RecupererSourcesSelectionnees()
        {
            List<string> sourcesSelectionnees = new List<string>();
            foreach (var item in listeSourcesSelectionnees.Items)
            {
                sourcesSelectionnees.Add(item.ToString());
            }
            return sourcesSelectionnees;
        }
    }
}
