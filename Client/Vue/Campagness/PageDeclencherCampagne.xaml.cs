
using Client.Exceptions;
using Client.VueModel.Prospectss;
using Client.VueModel.Scenarioss;
using MessageBox = HandyControl.Controls.MessageBox;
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
using Client.VueModel.Conversationss;

namespace Client.ChatBotProj.Vue
{
    /// <summary>
    /// Logique d'interaction pour PageDeclencherCampagne.xaml
    /// </summary>
    public partial class PageDeclencherCampagne : Page
    {
        private Frame parent;

        private ScenariosVM scenariosVM = new ScenariosVM();

        private ConversationsVM conversationsVM = new ConversationsVM();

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


            MessageBoxResult userResponse = MessageBoxResult.Yes;
            string errorMessage = string.Empty;
            bool canContinue = true;

            try
            {
                // Vérifier les prospects avec une conversation en cours
                List<ProspectVM> prospectsAvecConversations = await conversationsVM.RecupererProspectsAvecConversationEnCours(prospectsVM);

                // Construire le message s'il y a des conversations en cours
                if (prospectsAvecConversations.Any())
                {
                    string message = Ressources.Strings.conversationEnCours+"\n" +
                                     $"{string.Join(", ", prospectsAvecConversations.Select(p => p.nomComplet))}\n\n" +
                                     Ressources.Strings.confdeclencherCampagne;
                    userResponse = MessageBox.Show(message, Ressources.Strings.attention, MessageBoxButton.YesNo, MessageBoxImage.Warning);
                }

                // Vérifier si l'utilisateur refuse de continuer
                if (userResponse == MessageBoxResult.No)
                {
                    canContinue = false;
                }

                // Vérifier les champs nécessaires pour déclencher la campagne
                if (canContinue && (!(ScenarioListBox.SelectedItem is ScenarioVM selectedScenario) || string.IsNullOrWhiteSpace(nomCampagne.Text)))
                {
                    errorMessage = Ressources.Strings.erreurDeclencherCampagne;
                    canContinue = false;
                }

                // Déclencher la campagne si tout est valide
                if (canContinue)
                {
                    selectedScenario = (ScenarioVM)ScenarioListBox.SelectedItem; // Déjà vérifié
                    await scenariosVM.DeclencherCampagne(selectedScenario, prospectsVM, nomCampagne.Text);
                    MessageBox.Show(Ressources.Strings.succesDeclencherCampagne, Ressources.Strings.succes, MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                // Gérer les exceptions inattendues
                errorMessage = $"Une erreur inattendue s'est produite : {ex.Message}";
            }

            // Afficher un message d'erreur si nécessaire
            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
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
