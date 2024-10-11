using Client.VueModel;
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

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour FiltrerProspect.xaml
    /// </summary>
    public partial class FenetreFiltrerProspect : Window
    {
        ProspectsVM vueModel;
        public FenetreFiltrerProspect(ProspectsVM vueModel)
        {
            InitializeComponent();
            this.vueModel = vueModel;
        }

        /// <summary>
        /// Ajoute la source sélectionnée dans la ComboBox à la ListBox des sources sélectionnées.
        /// </summary>
        private void btnAjouterSource_Click(object sender, RoutedEventArgs e)
        {
            // Récupérer la source sélectionnée
            var selectedSource = cmbSources.SelectedItem;

            // Ajouter la source à la ListBox si elle n'est pas déjà présente
            if (selectedSource != null && !lstSourcesSelectionnees.Items.Contains(selectedSource))
            {
                lstSourcesSelectionnees.Items.Add(selectedSource);
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une source valide ou vérifier si elle est déjà ajoutée.", "Source non valide", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Lancer la recherche avec les critères saisis.
        /// </summary>
        private void btnLancerRecherche_Click(object sender, RoutedEventArgs e)
        {
            // Récupérer les valeurs saisies
            string nom = txtNom.Text;
            string prenom = txtPrenom.Text;

            // Récupérer les sources sélectionnées
            var sourcesSelectionnees = new System.Collections.Generic.List<string>();
            foreach (var item in lstSourcesSelectionnees.Items)
            {
                sourcesSelectionnees.Add(item.ToString());
            }

            this.vueModel.FiltrerProspect(nom, prenom, sourcesSelectionnees);
            // Afficher un message pour illustrer le lancement de la recherche
            string message = $"Recherche lancée pour Nom: {nom}, Prénom: {prenom}, Sources: {string.Join(", ", sourcesSelectionnees)}";
            MessageBox.Show(message, "Critères de Recherche", MessageBoxButton.OK, MessageBoxImage.Information);

            // Ajoute ici le code pour lancer la recherche réelle (appel BDD ou filtrage local)
        }
    }

}
