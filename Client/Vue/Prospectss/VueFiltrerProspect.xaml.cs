using Client.Exceptions;
using Client.Model.Prospectss.FiltreProspect;
using Client.Reseau;
using Client.VueModel.Prospectss;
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


namespace Client.Vue.Prospectss
{
    /// <summary>
    /// Logique d'interaction pour FiltrerProspect.xaml
    /// Ce UserControl permet d'appliquer différents filtres pour affiner la recherche de prospects.
    /// </summary>
    public partial class VueFiltrerProspect : UserControl
    {
        private ProspectsVM vueModel;
        private FiltresProspects filtre;

        public FiltresProspects Filtre { get => filtre;  }

        /// <summary>
        /// Constructeur de la classe VueFiltrerProspect.
        /// Initialise les composants de la vue et récupère les sources disponibles.
        /// </summary>
        /// <param name="vueModel">Le ViewModel de la classe ProspectsVM utilisé pour interagir avec les prospects.</param>
        public VueFiltrerProspect(ProspectsVM vueModel, FiltresProspects filtre)
        {
            InitializeComponent();
            this.vueModel = vueModel;
            this.filtre = filtre;
            this.InitialiserSources();
            this.InitialiserAvecValeursDuFiltre();   
        }


        private void btnAjouterSource_Click(object sender, RoutedEventArgs e)
        {
            TransfererSource(listeboxSources, listeSourcesSelectionnees, "sources disponibles");
        }

        private async void InitialiserSources()
        {
            List<string> sources = new List<string>();

            try
            {
                sources = await vueModel.RecupererToutesSources();
            }
            catch (ExceptionReseau ex)
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = ex.Message,
                    Caption = "Erreur réseau",
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.ErrorGeometry,
                    StyleKey = "MessageBoxCustom"
                });
            }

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
                filtre.sourcesFiltrees = RecupererSourcesSelectionnees();
                filtre.dateDebut = dateDebut.SelectedDate;
                filtre.dateFin = dateFin.SelectedDate;
                              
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
            catch (ExceptionReseau ex)
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = ex.Message,
                    Caption = "Erreur réseau",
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

        /// <summary>
        /// Initialise les éléments de la page avec les valeurs actuelles du filtre.
        /// </summary>
        private void InitialiserAvecValeursDuFiltre()
        {
            // Initialiser les dates de début et de fin
            dateDebut.SelectedDate = filtre.dateDebut;
            dateFin.SelectedDate = filtre.dateFin;

           
            // Initialiser les sources filtrées
            listeSourcesSelectionnees.Items.Clear();
            foreach (var source in filtre.sourcesFiltrees)
            {
                listeSourcesSelectionnees.Items.Add(source);
            }

            // Réinitialiser la liste des sources disponibles en excluant les sources déjà sélectionnées
            InitialiserSourcesDisponibles();
        }

        /// <summary>
        /// Initialise la liste des sources disponibles en excluant les sources déjà sélectionnées.
        /// </summary>
        private async void InitialiserSourcesDisponibles()
        {
            // Récupère toutes les sources
            List<string> toutesLesSources = await vueModel.RecupererToutesSources();

            // Exclut les sources qui sont déjà sélectionnées dans `listeSourcesSelectionnees`
            listeboxSources.Items.Clear();
            foreach (var source in toutesLesSources)
            {
                if (!filtre.sourcesFiltrees.Contains(source))
                {
                    listeboxSources.Items.Add(source);
                }
            }
        }
    }
}
