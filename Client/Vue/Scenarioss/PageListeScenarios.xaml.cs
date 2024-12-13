using Client.Exceptions;
using Client.Reseau;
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
using MessageBox = HandyControl.Controls.MessageBox;

namespace Client.Vue.Scenarioss
{
    /// <summary>
    /// Logique d'interaction pour PageListeScenarios.xaml
    /// </summary>
    public partial class PageListeScenarios : Page
    {
        private Frame parent;
        private ScenariosVM scenariosVM;

        /// <summary>
        /// Constructeur par initialisation
        /// </summary>
        /// <param name="parent">frame parent</param>
        /// <param name="scenariosVM">scenariosVM contenant tous les scénarios</param>
        public PageListeScenarios(Frame parent, ScenariosVM scenariosVM)
        {
            InitializeComponent();

            this.parent = parent;
            this.scenariosVM = scenariosVM;
            DataContext = this.scenariosVM;


            this.scenariosVM.PropertyChanged += scenariosVM_PropertyChanged;

            this.scenariosVM.SetScenarios();
        }

        /// <summary>
        /// Met à jour la liste des scénarios à chaque modification de celle-ci
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void scenariosVM_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(scenariosVM.listeScenarios))
            {
                this.MAJScenarios();
            }
        }

        /// <summary>
        /// Met à jour la liste des scénarios
        /// </summary>
        private void MAJScenarios()
        {
            ScenariosListBox.Items.Refresh();

            // Affichage d'un texte "Aucun scénario" la listbox est vide (pas de scénario)
            if (ScenariosListBox.Items.Count == 0) TexteAucunScenario.Visibility = Visibility.Visible;
            else TexteAucunScenario.Visibility = Visibility.Hidden;
        }

        /// <summary>
        /// Double clique sur un scénario pour le modifier
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ScenariosListBox_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ScenariosListBox.SelectedItem is ScenarioVM)
            {
                //
                parent.Navigate(new PageAfficherScenario(parent, scenariosVM,(ScenarioVM)ScenariosListBox.SelectedItem));
            }
        }

        /// <summary>
        /// Clic sur l'option "Ajouter" pour ajouter un scénario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAjouterScenario_Click(object sender, RoutedEventArgs e)
        {
            ScenarioVM scenario = new ScenarioVM();
            parent.Navigate(new PageCreationScenario(parent, scenariosVM, scenario));
        }

        /// <summary>
        /// Clic sur l'option "Modifier" pour modifier un scénario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ModifierScenario_Click(object sender, RoutedEventArgs e)
        {
            if (ScenariosListBox.SelectedItem is ScenarioVM scenarioVM)
            {
                parent.Navigate(new PageModifierScenario(parent, scenariosVM, scenarioVM));
            }
        }

        /// <summary>
        /// Clic sur l'option "Supprimer" pour supprimer un scénario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void SupprimerScenario_Click(object sender, RoutedEventArgs e)
        {
            if (ScenariosListBox.SelectedItem is ScenarioVM scenarioVM)
            {
                MessageBoxResult? result = MessageBox.Show(new MessageBoxInfo
                {
                    Message = Client.Ressources.Strings.confirmSupprimerScenario,
                    Caption = Client.Ressources.Strings.confirmation,
                    Button = MessageBoxButton.YesNo,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.AskGeometry,
                    StyleKey = "MessageBoxCustom"
                });

                if (result == MessageBoxResult.Yes)
                {

                    try
                    {
                        ApiReponse apiReponse = await scenariosVM.SupprimerScenario(scenarioVM);

                        switch (apiReponse.Success)
                        {
                            case 0: // cas : aucun problème
                                MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = apiReponse.Message,
                                    Caption = Client.Ressources.Strings.succes,
                                    Button = MessageBoxButton.OK,
                                    IconBrushKey = ResourceToken.SuccessBrush,
                                    IconKey = ResourceToken.SuccessGeometry,
                                    StyleKey = "MessageBoxCustom"
                                });
                                break;
                            case 1: // cas : référence dans Conversations
                                MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = apiReponse.Message,
                                    Caption = Client.Ressources.Strings.erreur,
                                    Button = MessageBoxButton.OK,
                                    IconBrushKey = ResourceToken.AccentBrush,
                                    IconKey = ResourceToken.WarningGeometry,
                                    StyleKey = "MessageBoxCustom"
                                });
                                break;
                            default: // cas : erreur générale
                                MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = apiReponse.Message,
                                    Caption = Client.Ressources.Strings.erreur,
                                    Button = MessageBoxButton.OK,
                                    IconBrushKey = ResourceToken.AccentBrush,
                                    IconKey = ResourceToken.WarningGeometry,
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
                }
                
            }
        }
    }
}
