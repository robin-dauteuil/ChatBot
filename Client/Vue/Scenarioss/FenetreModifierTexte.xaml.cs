using Client.Model.Scenarioss;
using Client.Vue.Scenarioss.Ressources;
using System;
using System.Collections.Generic;
using System.Globalization;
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

        /// <summary>
        /// Constructeur par initialisation
        /// </summary>
        /// <param name="bouton">bouton principale du noeud cliqué</param>
        /// <param name="estQuestion">vrai si question, faux si réponse</param>
        public FenetreModifierTexte(Button bouton, bool estQuestion)
        {
            InitializeComponent();
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Ressources/logo.ico"));
            btnAModifie = bouton; 
            texteBtn.Text = bouton.Content.ToString();
            this.estQuestion = estQuestion;

            if (estQuestion)
            {
                this.comboEtat.Visibility = Visibility.Collapsed;
            }
            else
            {
                comboEtat.ItemsSource = Enum.GetValues(typeof(EtatReponse));
                comboEtat.SelectedItem = DeterminerEtatReponse();
            }

            texteBtn.Focus();
        }

        /// <summary>
        /// Détermine l'état de la réponse en fonction de la couleur du bouton
        /// </summary>
        /// <returns></returns>
        private EtatReponse DeterminerEtatReponse()
        {
            EtatReponse etat = EtatReponse.NEUTRE;

            switch (btnAModifie.Background)
            {
                case SolidColorBrush color when color == CouleursEtatReponse.ObtenirCouleurFond(EtatReponse.ACCORD):
                    etat = EtatReponse.ACCORD;
                    break;
                case SolidColorBrush color when color == CouleursEtatReponse.ObtenirCouleurFond(EtatReponse.REFUS):
                    etat = EtatReponse.REFUS;
                    break;
                default:
                    etat = EtatReponse.NEUTRE;
                    break;
            }

            return etat;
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
            if (!estQuestion) ModifierCouleurBouton();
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

        /// <summary>
        /// Modifie la couleur du bouton en fonction de l'état sélectionné
        /// </summary>
        private void ModifierCouleurBouton()
        {
            SolidColorBrush couleurFond;
            SolidColorBrush couleurBordure;

            switch (comboEtat.SelectedItem)
            {
                case EtatReponse.NEUTRE:
                    couleurFond = CouleursEtatReponse.ObtenirCouleurFond(EtatReponse.NEUTRE);
                    couleurBordure = CouleursEtatReponse.ObtenirCouleurBordure(EtatReponse.NEUTRE);
                    break;
                case EtatReponse.ACCORD:
                    couleurFond = CouleursEtatReponse.ObtenirCouleurFond(EtatReponse.ACCORD);
                    couleurBordure = CouleursEtatReponse.ObtenirCouleurBordure(EtatReponse.ACCORD);
                    break;
                case EtatReponse.REFUS:
                    couleurFond = CouleursEtatReponse.ObtenirCouleurFond(EtatReponse.REFUS);
                    couleurBordure = CouleursEtatReponse.ObtenirCouleurBordure(EtatReponse.REFUS);
                    break;
                default:
                    couleurFond = CouleursEtatReponse.ObtenirCouleurFond(EtatReponse.NEUTRE);
                    couleurBordure = CouleursEtatReponse.ObtenirCouleurBordure(EtatReponse.NEUTRE);
                    break;
            }

            btnAModifie.Background = couleurFond;
            btnAModifie.BorderBrush = couleurBordure;
        }
    }
}
