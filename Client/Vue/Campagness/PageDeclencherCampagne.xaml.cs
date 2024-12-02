
using Client.Exceptions;
using Client.VueModel.Prospectss;
using Client.VueModel.Scenarioss;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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

namespace Client.ChatBotProj.Vue
{
    /// <summary>
    /// Logique d'interaction pour PageDeclencherCampagne.xaml
    /// </summary>
    public partial class PageDeclencherCampagne : Page
    {
        private Frame parent;

        private ScenariosVM scenariosVM = new ScenariosVM();

        private ProspectsVM prospectsVM ;

        public PageDeclencherCampagne(Frame frame, ProspectsVM prospectsVM)
        {
            InitializeComponent();
            this.parent = frame;
            this.scenariosVM.PropertyChanged += scenariosVM_PropertyChanged;
            this.scenariosVM.SetScenarios();
            this.prospectsVM = prospectsVM;
           
        }


        /// <summary>
        /// Met à jour la liste des prospects à chaque modification de celle-ci
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void scenariosVM_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "listeScenarios")
            {
                this.MAJScenarios();
            }
        }


        /// <summary>
        /// Met à jour l'affichage de la liste des prospects dans le datagrid
        /// </summary>
        private void MAJScenarios()
        {
            this.ScenarioListBox.Items.Clear();
            IEnumerable<ScenarioVM> listScenarios = new List<ScenarioVM>();

            try
            {
                listScenarios = this.scenariosVM.listeScenarios;
            }
            catch (ExceptionReseau ex)
            {
                MessageBox.Show(ex.Message, "Erreur réseau", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            foreach (ScenarioVM scenario in listScenarios)
            {
                this.ScenarioListBox.Items.Add(scenario);
            }

            
        }


        /// <summary>
        /// Vérifie si les conditions pour activer le bouton Démarrer sont remplies
        /// (scénario sélectionné et nom de la campagne renseigné).
        /// </summary>
        private void VerifierEtatBoutonDeclencher()
        {
            // Vérifier si un scénario est sélectionné
            bool scenarioSelectionne = ScenarioListBox.SelectedItem != null;

            // Vérifier si un nom de campagne a été renseigné
            bool nomCampagneRenseigne = !string.IsNullOrWhiteSpace(nomCampagne.Text);

            // Activer le bouton Démarrer seulement si les deux conditions sont remplies
            DemarcheButton.IsEnabled = scenarioSelectionne && nomCampagneRenseigne;

            // Changer le curseur pour montrer l'état cliquable ou non
            DemarcheButton.Cursor = DemarcheButton.IsEnabled ? Cursors.Hand : Cursors.No;
        }



        public async void DemarcheButton_Click(object sender, RoutedEventArgs e)
        {
            // Vérifier si un scénario est sélectionné et si le nom de la campagne est renseigné
            if (ScenarioListBox.SelectedItem is ScenarioVM selectedScenario && !string.IsNullOrWhiteSpace(nomCampagne.Text))
            {
                try
                {
                    // Appeler la méthode pour déclencher la campagne
                    bool result = await scenariosVM.DeclencherCampagne(selectedScenario, prospectsVM, nomCampagne.Text);

                    
                }
                catch (Exception ex)
                {
                    // Gérer les exceptions inattendues
                    MessageBox.Show($"Une erreur inattendue s'est produite : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                // MessageBox pour indiquer que les champs nécessaires ne sont pas remplis
                MessageBox.Show("Veuillez sélectionner un scénario et saisir un nom pour la campagne.", "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        private void ScenarioListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            VerifierEtatBoutonDeclencher();
        }

        private void nomCampagne_TextChanged(object sender, TextChangedEventArgs e)
        {
            VerifierEtatBoutonDeclencher();

        }
    }
}
