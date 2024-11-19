using Client.Exceptions;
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
    /// </summary>
    public partial class VueFiltrerProspect : UserControl
    {
        ProspectsVM vueModel;

        public VueFiltrerProspect(ProspectsVM vueModel)
        {
            InitializeComponent();
            this.vueModel = vueModel;
            this.InitialiserSources();

            VoirListeNoire.IsChecked = false;
            VoirSansListeNoire.IsChecked = true;

        }

        /// <summary>
        /// Ajoute la source sélectionnée dans la ComboBox à la ListBox des sources sélectionnées.
        /// </summary>
        private void btnAjouterSource_Click(object sender, RoutedEventArgs e)
        {
            TransfererSource(listeboxSources, listeSourcesSelectionnees, "sources disponibles");
        }

        /// <summary>
        /// Initialise les sources en récupérant la liste de toutes les sources disponibles.
        /// </summary>
        private async void InitialiserSources()
        {
            List<string> sources = new List<string>();

            try
            {
                sources = await vueModel.RecupererToutesSources();
            }
            catch (ExceptionReseau ex)
            {
                MessageBox.Show(ex.Message, "Erreur réseau", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            listeboxSources.Items.Clear();
            foreach (string source in sources)
            {
                listeboxSources.Items.Add(source);
            }
        }

        /// <summary>
        /// Lancer la recherche avec les critères saisis.
        /// </summary>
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
            catch (ExceptionReseau ex)
            {
                MessageBox.Show(ex.Message, "Erreur réseau", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Retire la source sélectionnée de la ListBox des sources sélectionnées.
        /// </summary>
        private void btnRetirerSource_Click(object sender, RoutedEventArgs e)
        {
            TransfererSource(listeSourcesSelectionnees, listeboxSources, "sources sélectionnées");
        }

        /// <summary>
        /// Transfère une source entre deux ListBox.
        /// </summary>
        /// <param name="sourceListBox">La ListBox d'origine où la source est sélectionnée.</param>
        /// <param name="targetListBox">La ListBox cible où la source sera ajoutée.</param>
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

        /// <summary>
        /// Récupère les sources sélectionnées dans la ListBox des sources sélectionnées.
        /// </summary>
        /// <returns>Une liste des noms des sources sélectionnées.</returns>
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
