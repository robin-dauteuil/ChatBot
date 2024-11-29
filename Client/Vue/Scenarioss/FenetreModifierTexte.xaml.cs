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

namespace Client.Vue.Scenarioss
{
    /// <summary>
    /// Logique d'interaction pour FenetreModifierTexte.xaml
    /// </summary>
    public partial class FenetreModifierTexte : Window
    {
        private Button btnAModifie;
        private bool estQuestion;

        public FenetreModifierTexte(Button bouton, bool estQuestion)
        {
            InitializeComponent();
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Ressources/logo.ico"));

            btnAModifie = bouton;
            texteBtn.Text = bouton.Content.ToString();
            this.estQuestion = estQuestion;
            texteBtn.Focus();
        }

        /// <summary>
        /// Quand le focus est obtenu, si le texte est le texte par défaut, on le vide
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void texteBtn_GotFocus(object sender, RoutedEventArgs e)
        {
            if (texteBtn.Text == "- Question -" || texteBtn.Text == "- Réponse -")
            {
                texteBtn.Text = "";
            }
        }

        /// <summary>
        /// Quand le focus est perdu, si le texte est vide, on remet le texte par défaut
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void texteBtn_LostFocus(object sender, RoutedEventArgs e)
        {
            if (texteBtn.Text == "")
            {
                if (estQuestion)
                {
                    texteBtn.Text = "- Question -";
                }
                else
                {
                    texteBtn.Text = "- Réponse -";
                }
            }
        }

        /// <summary>
        /// Clic sur le bouton valider
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnValider_Click(object sender, RoutedEventArgs e)
        {
            btnAModifie.Content = texteBtn.Text;
            this.Close();
        }

        /// <summary>
        /// Clic sur le bouton annuler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
