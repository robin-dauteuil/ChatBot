using Client.Model.Prospectss;
using Client.Reseau;
using Client.VueModel;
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

        private void TelephoneTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string currentText = new string(textBoxRetirerListeNoire.Text.Where(char.IsDigit).ToArray());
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

            textBoxRetirerListeNoire.TextChanged -= TelephoneTextBox_TextChanged;
            textBoxRetirerListeNoire.Text = currentText;
            textBoxRetirerListeNoire.CaretIndex = textBoxRetirerListeNoire.Text.Length;
            textBoxRetirerListeNoire.TextChanged += TelephoneTextBox_TextChanged;
        }

        private async void ButtonRetirerListeNoire_Click(object sender, RoutedEventArgs e)
        {
            string telephoneSansEspaces = textBoxRetirerListeNoire.Text.Replace(" ", "");
            if ((!telephoneSansEspaces.All(chiffre => char.IsDigit(chiffre))) || telephoneSansEspaces.Length != 10)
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
                return;
            }
            ApiReponse apiReponse = await _prospectDAO.RetirerListeNoireProspect(telephoneSansEspaces);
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
