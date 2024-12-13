using Client.Exceptions;
using Client.Reseau;
using Client.Vue.Scenarioss.ArbreScenarios;
using Client.Vue.Scenarioss.ArbreScenarios.GraphLayout;
using Client.Vue.Scenarioss.ArbreScenarios.TreeContainer;
using Client.VueModel.Scenarioss;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using MessageBox = HandyControl.Controls.MessageBox;

namespace Client.Vue.Scenarioss
{
    /// <summary>
    /// Logique d'interaction pour PageModifierScenario.xaml
    /// </summary>
    public partial class PageModifierScenario : Page
    {
        private Frame parent;
        private ScenariosVM scenariosVM;
        private ScenarioVM scenarioVM;
        private bool estEnregistre;
        private VueScenario vueScenario;

        /// <summary>
        /// Constructeur par initialisation
        /// </summary>
        /// <param name="parent">frame parent</param>
        public PageModifierScenario(Frame parent, ScenariosVM scenariosVM, ScenarioVM scenarioVM)
        {
            InitializeComponent();
            this.parent = parent;
            this.scenariosVM = scenariosVM;
            this.scenarioVM = scenarioVM;
            this.estEnregistre = false;

            this.vueScenario = new VueScenario(scenariosVM, scenarioVM);
            vueScenario.InitialiserModifier();

            grillePrincipale.Children.Add(vueScenario);

            vueScenario.ClicBtnRetour += BtnRetour_Click;
            vueScenario.ClicBtnEnregistrer += BtnModifier_Click;
            vueScenario.BtnEnregistrer.Style = (Style)FindResource("BoutonModifier");

            // S'abonner à l'événement Navigating du Frame parent pour demander confirmation avant de quitter si le scénario n'est pas enregistré
            this.Loaded += (s, e) =>
            {
                parent.Navigating += DemanderConfirmationAvantQuitterSiPasEnregistre;
            };

            // Se désabonner quand la page est déchargée
            this.Unloaded += (s, e) =>
            {
                parent.Navigating -= DemanderConfirmationAvantQuitterSiPasEnregistre;
            };
        }

        /// <summary>
        /// Bouton pour modifier le scénario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void BtnModifier_Click(object sender, EventArgs e)
        {
            MessageBoxResult? result = MessageBox.Show(new MessageBoxInfo
            {
                Message = Client.Ressources.Strings.confirmModifScenario,
                Caption = Client.Ressources.Strings.confirmation,
                Button = MessageBoxButton.YesNo,
                IconBrushKey = ResourceToken.AccentBrush,
                IconKey = ResourceToken.AskGeometry,
                StyleKey = "MessageBoxCustom"
            });

            if (result == MessageBoxResult.Yes)
            {
                string message = vueScenario.VerifierScenario();

                if (message != "")
                {
                    MessageBox.Show(new MessageBoxInfo
                    {
                        Message = Client.Ressources.Strings.scenarioInvalide + "\n\n" + message,
                        Caption = Client.Ressources.Strings.erreur,
                        Button = MessageBoxButton.OK,
                        IconBrushKey = ResourceToken.AccentBrush,
                        IconKey = ResourceToken.ErrorGeometry,
                        StyleKey = "MessageBoxCustom"
                    });
                }

                else
                {
                    try
                    {
                        scenarioVM.CreerQuestionsScenario();
                        ApiReponse apiReponse = await scenariosVM.EnregistrerScenario(scenarioVM);

                        switch (apiReponse.Success)
                        {
                            case 0:
                                MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = apiReponse.Message,
                                    Caption = Client.Ressources.Strings.succes,
                                    Button = MessageBoxButton.OK,
                                    IconBrushKey = ResourceToken.SuccessBrush,
                                    IconKey = ResourceToken.SuccessGeometry,
                                    StyleKey = "MessageBoxCustom"
                                });
                                this.estEnregistre = true;
                                this.parent.Navigate(new PageListeScenarios(parent, scenariosVM));
                                break;
                            default:
                                MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = apiReponse.Message,
                                    Caption = Client.Ressources.Strings.erreur,
                                    Button = MessageBoxButton.OK,
                                    IconBrushKey = ResourceToken.AccentBrush,
                                    IconKey = ResourceToken.ErrorGeometry,
                                    StyleKey = "MessageBoxCustom"
                                });
                                break;
                        }
                    }
                    catch (ExceptionReseau ex)
                    {
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = ex.Message,
                            Caption = Client.Ressources.Strings.erreurReseau,
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.AccentBrush,
                            IconKey = ResourceToken.ErrorGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                    }
                    catch (ExceptionArbre ex)
                    {
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = ex.Message,
                            Caption = Client.Ressources.Strings.erreur,
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.AccentBrush,
                            IconKey = ResourceToken.ErrorGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                    }
                }
            }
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

        /// <summary>
        /// Afficher un message de confirmation avant de quitter la page si le scénario n'est pas enregistré
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DemanderConfirmationAvantQuitterSiPasEnregistre(object sender, NavigatingCancelEventArgs e)
        {
            if (!estEnregistre)
            {
                MessageBoxResult? result = MessageBox.Show(new MessageBoxInfo
                {
                    Message = Client.Ressources.Strings.confirmQuitterScenario,
                    Caption = Client.Ressources.Strings.confirmation,
                    Button = MessageBoxButton.YesNo,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.WarningGeometry,
                    StyleKey = "MessageBoxCustom"
                });

                if (result == MessageBoxResult.No)
                {
                    // Annuler la navigation
                    e.Cancel = true;
                }
            }
        }
    }
}
