using Client.Model.Prospectss;
using Client.Reseau;
using Client.VueModel;
using Client.VueModel.Prospectss;
using HandyControl.Data;
using System;
using System.Collections.Generic;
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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MessageBox = HandyControl.Controls.MessageBox;

namespace Client.Vue.Paramètres
{
    /// <summary>
    /// Logique d'interaction pour FenetreRetirerDeListeNoire.xaml
    /// </summary>
    public partial class FenetreRetirerDeListeNoire : Window
    {
        private IProspectDAO _prospectDAO;

        private ProspectsVM _prospectsVM = new ProspectsVM(new Prospects());
        public FenetreRetirerDeListeNoire()
        {
            InitializeComponent();
            _prospectDAO = new ProspectDAO();

            this.ResizeMode = ResizeMode.NoResize; //empêche le changement de taille de la fenêtre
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

        private string FilterToDigits(string input, int maxLength)
        {
            var digits = input.Where(char.IsDigit);
            return new string(digits.Take(maxLength).ToArray());
        }

        private void TelephoneTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            int maxLength = Constants.tailleNumTel;
            string currentText = FilterToDigits(textBoxRetirerListeNoire.Text, maxLength);
            if (currentText.Length > maxLength)
            {
                currentText = currentText.Substring(0, maxLength);
            }

            if (currentText.Length > 0)
            {
                var formattedText = new StringBuilder();

                // Parcourir le texte par groupes de 2
                for (int i = 0; i < currentText.Length; i += 2)
                {
                    // Ajouter un espace entre les groupes, sauf pour le premier
                    if (i > 0)
                    {
                        formattedText.Append(" ");
                    }

                    // Ajouter un groupe de 2 caractères (ou moins pour le dernier groupe)
                    formattedText.Append(currentText.Substring(i, Math.Min(2, currentText.Length - i)));
                }

                currentText = formattedText.ToString();
            }

            textBoxRetirerListeNoire.TextChanged -= TelephoneTextBox_TextChanged;
            textBoxRetirerListeNoire.Text = currentText;
            textBoxRetirerListeNoire.CaretIndex = textBoxRetirerListeNoire.Text.Length;
            textBoxRetirerListeNoire.TextChanged += TelephoneTextBox_TextChanged;
        }

        private async void ButtonRetirerListeNoire_Click(object sender, RoutedEventArgs e)
        {
            string telephoneSansEspaces = textBoxRetirerListeNoire.Text.Replace(" ", "");
            if (!TelephoneValidateur.EstValide(telephoneSansEspaces))
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = "Le téléphone n'est pas valide, il doit contenir 10 caractères.",
                    Caption = "Attention",
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.WarningGeometry,
                    StyleKey = "MessageBoxCustom"
                });

            }
            else
            {
                ApiReponse apiReponse = await _prospectsVM.RetirerListeNoireProspect(telephoneSansEspaces);
                switch (apiReponse.Success)
                {
                    case 0:
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = apiReponse.Message,
                            Caption = "Succès",
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.SuccessBrush,
                            IconKey = ResourceToken.SuccessGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                        this.Close();
                        break;
                    default:
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = apiReponse.Message,
                            Caption = "Erreur",
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.AccentBrush,
                            IconKey = ResourceToken.ErrorGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                        break;
                }
            }
                
        }
    }
}
