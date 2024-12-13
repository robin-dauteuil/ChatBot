using Client.Exceptions;
using Client.Model.Scenarioss;
using Client.Reseau;
using Client.Vue.Scenarioss.ArbreScenarios;
using Client.Vue.Scenarioss.ArbreScenarios.TreeContainer;
using Client.Vue.Scenarioss.Ressources.TreeContainer;
using Client.VueModel.Scenarioss;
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

namespace Client.Vue.Scenarioss
{
    /// <summary>
    /// Logique d'interaction pour PageAfficherScenario.xaml
    /// </summary>
    public partial class PageAfficherScenario : Page
    {
        private Frame parent;
        private ScenarioVM scenarioVM;
        private ScenariosVM scenariosVM;
        private VueScenario vueScenario;

        /// <summary>
        /// Constructeur par initialisation
        /// </summary>
        /// <param name="parent">frame parent</param>
        /// <param name="scenarioVM">scénario à afficher</param>
        public PageAfficherScenario(Frame parent, ScenariosVM scenariosVM, ScenarioVM scenarioVM)
        {
            InitializeComponent();
            this.parent = parent;
            this.scenarioVM = scenarioVM;
            this.scenariosVM = scenariosVM;

            this.vueScenario = new VueScenario(scenariosVM, scenarioVM);
            vueScenario.InitialiserAfficher();

            grillePrincipale.Children.Add(vueScenario);

            vueScenario.ClicBtnRetour += BtnRetour_Click;
            vueScenario.ClicBtnEnregistrer += BtnModifier_Click;
            vueScenario.BtnEnregistrer.Style = (Style)FindResource("BoutonModifier");

            DataContext = scenarioVM;

            this.Loaded += async (s, e) =>
            {
                await DesactiverBoutonModifierSiBesoin();
            };
        }

        /// <summary>
        /// Désactiver le bouton modifier si le scénario est utilisé dans une conversation
        /// </summary>
        /// <returns></returns>
        private async Task DesactiverBoutonModifierSiBesoin()
        {
            ApiReponse apiReponse = await scenariosVM.VerifierQuestionsScenario(scenarioVM.Id);
            if (apiReponse.Success == 1)
            {
                vueScenario.BtnEnregistrer.Style = (Style)FindResource("BoutonModifierDesactive");
                vueScenario.ClicBtnEnregistrer -= BtnModifier_Click;
                vueScenario.BtnEnregistrer.ToolTip = "Ce scénario ne peut pas être modifié car il est utilisé dans une ou plusieurs conversation(s) en cours.";
            }
        }

        /// <summary>
        /// Clic sur le bouton modifier
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnModifier_Click(object sender, EventArgs e)
        {
            parent.Navigate(new PageModifierScenario(parent, scenariosVM, scenarioVM));
        }

        /// <summary>
        /// Clic sur le bouton pour retourner à la liste des scénarios
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnRetour_Click(object sender, EventArgs e)
        {
            this.parent.GoBack();
        }
    }
}
