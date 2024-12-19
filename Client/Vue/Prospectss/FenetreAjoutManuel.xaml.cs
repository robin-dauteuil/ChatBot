using HandyControl.Data;
using Client.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit;
using MessageBox = HandyControl.Controls.MessageBox;
using Client.VueModel.Prospectss;
using Client.Reseau;


namespace Client.Vue.Prospectss
{
    /// <summary>
    /// Logique d'interaction pour AjoutManuelProspect.xaml
    /// </summary>
    public partial class FenetreAjoutManuel : System.Windows.Window
    {
        private ProspectsVM vueModel;

        private ProspectVM prospectVueModel;

        private int textBoxCount = 1;
        // ...

        public FenetreAjoutManuel(ProspectsVM vueModel)
        {
            InitializeComponent();
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Ressources/logo.ico"));
            this.ResizeMode = ResizeMode.NoResize; //empêche le changement de taille de la fenêtre

            this.prospectVueModel = new ProspectVM();
            this.DataContext = this.prospectVueModel;
            this.vueModel = vueModel;
        }

        public ProspectVM ProspectVueModel
        {
            get { return prospectVueModel; }
            set
            {
                prospectVueModel = value;
                this.DataContext = this.prospectVueModel;
            }
        }

        /// <summary>
        /// Permet de vérifier si l'entrée dans la textbox est bien un chiffre
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TelephoneTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
            {
                Regex regex = new Regex("[^0-9]+");
                e.Handled = regex.IsMatch(e.Text);
            }             
        }

        private void TelephoneTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string currentText = new string(TelephoneTextBox.Text.Where(char.IsDigit).ToArray());
            if (currentText.Length > 10)
            {
                currentText = currentText.Substring(0, 10);
            }

            // Formater le numéro de téléphone en groupes de 2 chiffres
            if (currentText.Length > 0)
            {
                currentText = string.Format("{0} {1} {2} {3} {4}",
                    currentText.Substring(0, Math.Min(2, currentText.Length)),
                    currentText.Length > 2 ? currentText.Substring(2, Math.Min(2, currentText.Length - 2)) : "",
                    currentText.Length > 4 ? currentText.Substring(4, Math.Min(2, currentText.Length - 4)) : "",
                    currentText.Length > 6 ? currentText.Substring(6, Math.Min(2, currentText.Length - 6)) : "",
                    currentText.Length > 8 ? currentText.Substring(8, Math.Min(2, currentText.Length - 8)) : "").Trim();
            }

            TelephoneTextBox.TextChanged -= TelephoneTextBox_TextChanged;
            TelephoneTextBox.Text = currentText;
            TelephoneTextBox.CaretIndex = TelephoneTextBox.Text.Length;
            TelephoneTextBox.TextChanged += TelephoneTextBox_TextChanged;
        }

        private async void BoutonAjouterClick(object sender, RoutedEventArgs e)
        {
            //permet d'avoir le numéro de téléphone sans espace (le formatage dans la page rajoute des espaces)
            string telephoneSansEspaces = TelephoneTextBox.Text.Replace(" ", "");
            prospectVueModel.telephone = telephoneSansEspaces;

            //vérifie chaque textbox
            if (string.IsNullOrWhiteSpace(NomTextBox.Text) || string.IsNullOrWhiteSpace(PrenomTextBox.Text) || string.IsNullOrWhiteSpace(TelephoneTextBox.Text) || string.IsNullOrWhiteSpace(SourceTextBox.Text))
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = Ressources.Strings.champIncomplet,
                    Caption = Ressources.Strings.attention,
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.WarningGeometry,
                    StyleKey = "MessageBoxCustom"
                });
            }
            else if (telephoneSansEspaces.Length < 10)
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = Ressources.Strings.erreurMinTel10,
                    Caption = Ressources.Strings.attention,
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.WarningGeometry,
                    StyleKey = "MessageBoxCustom"
                });
            }
            else
            {
                if (vueModel.listeProspects != null)
                {
                    RecupererSource(this.prospectVueModel);
                    MessageBoxResult? result = null;
                    ///récupère premier prospect qui a son téléphone égal au téléphone rentré
                    ProspectVM? prospectvm = vueModel.listeProspects.FirstOrDefault(model => model.telephone == telephoneSansEspaces);
                    if (prospectvm != null)
                    {
                        if (prospectvm.sources.Count() >= 3)
                        {
                            MessageBox.Show(new MessageBoxInfo
                            {
                                Message = Ressources.Strings.prospect3sources,
                                Caption = Ressources.Strings.attention,
                                Button = MessageBoxButton.OK,
                                IconBrushKey = ResourceToken.AccentBrush,
                                IconKey = ResourceToken.WarningGeometry,
                                StyleKey = "MessageBoxCustom"
                            });
                        }
                        else
                        {
                            try
                            {
                                // confirmation par l'utilisateur
                                result = MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = "Ce prospect existe déjà. Voulez vous lui rajouter comme nouvelle source " + SourceTextBox.Text + " ?",
                                    Caption = Ressources.Strings.attention,
                                    Button = MessageBoxButton.YesNo,
                                    IconBrushKey = ResourceToken.AccentBrush,
                                    IconKey = ResourceToken.AskGeometry,
                                    StyleKey = "MessageBoxCustom"
                                });
                                if (result == MessageBoxResult.Yes)
                                {
                                    await vueModel.AjouterSourceProspect(this.prospectVueModel);
                                }
                            }
                            catch (ExceptionReseau ex)
                            {
                                System.Windows.MessageBox.Show(ex.Message, "Erreur réseau", MessageBoxButton.OK, MessageBoxImage.Error);
                            }

                        }
                    }
                    else
                    {
                        

                        try
                        {
                            result = MessageBoxResult.Yes;

                            ApiReponse apiReponse = await vueModel.AjouterProspect(this.prospectVueModel);
                            if(apiReponse.Success == 0)
                            {
                                MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = apiReponse.Message,
                                    Caption = "Succès",
                                    Button = MessageBoxButton.OK,
                                    IconBrushKey = ResourceToken.SuccessBrush,
                                    IconKey = ResourceToken.SuccessGeometry,
                                    StyleKey = "MessageBoxCustom"
                                });
                            }
                            else
                            {
                                MessageBox.Show(new MessageBoxInfo
                                {
                                    Message = apiReponse.Message,
                                    Caption = "Erreur",
                                    Button = MessageBoxButton.OK,
                                    IconBrushKey = ResourceToken.AccentBrush,
                                    IconKey = ResourceToken.ErrorGeometry,
                                    StyleKey = "MessageBoxCustom"
                                });
                            }
                            
                        }
                        catch (ExceptionReseau ex)
                        {
                            System.Windows.MessageBox.Show(ex.Message, "Erreur réseau", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    if (result == MessageBoxResult.Yes) this.Close();
                }
            }
        }

        private void RecupererSource(ProspectVM prospectVM)
        {
            prospectVM.sources.Add(SourceTextBox.Text);
        }

        private void BoutonAnnulerClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
