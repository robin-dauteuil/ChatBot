using Client.Model.Scenarioss;
using Client.Vue.Scenarioss.Ressources;
using System;
using System.Collections.Generic;
using System.Globalization;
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
using Xceed.Wpf.Toolkit;

namespace Client.Vue.Scenarioss
{
    /// <summary>
    /// Logique d'interaction pour FenetreModifierTexte.xaml
    /// </summary>
    public partial class FenetreModifierTexte : Window
    {
        private Button btnAModifie;
        private bool estQuestion;
        private bool estEnCoursDeMiseEnForme;

        /// <summary>
        /// Constructeur par initialisation
        /// </summary>
        /// <param name="bouton">bouton principale du noeud cliqué</param>
        /// <param name="estQuestion">vrai si question, faux si réponse</param>
        public FenetreModifierTexte(Button bouton, bool estQuestion)
        {
            InitializeComponent();
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Ressources/logo.ico"));

            this.estEnCoursDeMiseEnForme = false;
            this.btnAModifie = bouton;
            this.estQuestion = estQuestion;
            
            // Récupérer le texte du bouton et l'afficher dans la zone de texte
            TextBlock texteBouton = (TextBlock)btnAModifie.Content;
            texteBtn.Document.Blocks.Clear();
            texteBtn.AppendText(texteBouton.Text);
            
            // Positionner le curseur à la fin du texte
            texteBtn.CaretPosition = texteBtn.Document.ContentEnd;
            texteBtn.ScrollToEnd();
            
            
            if (estQuestion)
            {
                this.comboEtat.Visibility = Visibility.Collapsed;
                
                // Si c'est une question, on prend en compte les balises de formatage ({nom} et {prénom})
                texteBtn.TextChanged += texteBtn_TextChanged;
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
            TextRange textRange = new TextRange(texteBtn.Document.ContentStart, texteBtn.Document.ContentEnd);
            string cleanedText = textRange.Text.TrimEnd('\r', '\n');
            if (cleanedText == "- Question -" || cleanedText == "- Réponse -")
            {
                texteBtn.Document.Blocks.Clear();
            }
        }

        /// <summary>
        /// Quand le focus est perdu, si le texte est vide, on remet le texte par défaut
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void texteBtn_LostFocus(object sender, RoutedEventArgs e)
        {
            TextRange textRange = new TextRange(texteBtn.Document.ContentStart, texteBtn.Document.ContentEnd);
            string cleanedText = textRange.Text.TrimEnd('\r', '\n');
            if (cleanedText == "")
            {
                if (estQuestion)
                {
                    texteBtn.Document.Blocks.Clear();
                    texteBtn.AppendText("- Question -");
                }
                else
                {
                    texteBtn.Document.Blocks.Clear();
                    texteBtn.AppendText("- Réponse -");
                }
            }
        }

        /// <summary>
        /// Événement appelé lors de la modification du texte dans la zone de texte riche (texteBtn).
        /// Cette méthode met en gras et en bleu toutes les occurrences de {nom} et {prénom}.
        /// Le drapeau estEnCoursDeMiseEnForme empêche les boucles infinies lorsque le texte est modifié pendant la mise en forme.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void texteBtn_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!estEnCoursDeMiseEnForme)
            {
                estEnCoursDeMiseEnForme = true;
                var zoneTexte = sender as System.Windows.Controls.RichTextBox;

                if (zoneTexte != null)
                {
                    TextRange plageComplete = new TextRange(zoneTexte.Document.ContentStart, zoneTexte.Document.ContentEnd);
                    string texteComplet = plageComplete.Text;

                    // Supprimer tout formatage existant
                    plageComplete.ClearAllProperties();

                    string[] motsCles = { "{nom}", "{prénom}" };

                    foreach (var motCle in motsCles)
                    {
                        int indexDepart = 0;
                        while ((indexDepart = texteComplet.IndexOf(motCle, indexDepart, StringComparison.OrdinalIgnoreCase)) != -1)
                        {
                            TextPointer pointeurDebut = ObtenirPositionTexteAvecDecalage(zoneTexte.Document.ContentStart, indexDepart);
                            TextPointer pointeurFin = ObtenirPositionTexteAvecDecalage(zoneTexte.Document.ContentStart, indexDepart + motCle.Length);

                            if (pointeurDebut != null && pointeurFin != null)
                            {
                                TextRange selection = new TextRange(pointeurDebut, pointeurFin);
                                selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Bold);
                                selection.ApplyPropertyValue(TextElement.ForegroundProperty, Brushes.Blue);
                            }

                            indexDepart += motCle.Length;
                        }
                    }
                }

                estEnCoursDeMiseEnForme = false;
            }
        }

        /// <summary>
        /// Cette méthode calcule la position d'un TextPointer à partir d'un point de départ et d'un décalage (en nombre de caractères).
        /// Elle parcourt le document du RichTextBox jusqu'à atteindre la position spécifiée.
        /// </summary>
        /// <param name="pointDeDepart">Le TextPointer à partir duquel commencer la recherche.</param>
        /// <param name="decalage">Le nombre de caractères à avancer depuis le point de départ.</param>
        /// <returns>Un TextPointer positionné au décalage spécifié, ou null si ce décalage ne peut être atteint.</returns>
        private TextPointer ObtenirPositionTexteAvecDecalage(TextPointer pointDeDepart, int decalage)
        {
            TextPointer resultat = null;
            TextPointer curseur = pointDeDepart;
            int caracteresRestants = decalage;
            bool traitement = true;

            while (curseur != null && caracteresRestants > 0 && traitement)
            {
                var contexte = curseur.GetPointerContext(LogicalDirection.Forward);
                if (contexte == TextPointerContext.Text)
                {
                    string segmentTexte = curseur.GetTextInRun(LogicalDirection.Forward);
                    if (segmentTexte.Length > caracteresRestants)
                    {
                        resultat = curseur.GetPositionAtOffset(caracteresRestants);
                        traitement = false;
                    }
                    else
                    {
                        caracteresRestants -= segmentTexte.Length;
                        curseur = curseur.GetPositionAtOffset(segmentTexte.Length);
                        if (caracteresRestants == 0)
                        {
                            resultat = curseur;
                        }
                    }
                }
                else
                {
                    curseur = curseur.GetNextContextPosition(LogicalDirection.Forward);
                    if (caracteresRestants == 0)
                    {
                        resultat = curseur;
                    }
                }
            }

            if (resultat == null && curseur != null && caracteresRestants == 0)
            {
                resultat = curseur;
            }

            return resultat;
        }


        /// <summary>
        /// Clic sur le bouton valider
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnValider_Click(object sender, RoutedEventArgs e)
        {
            if (!estQuestion) ModifierCouleurBouton();
            TextRange textRange = new TextRange(texteBtn.Document.ContentStart, texteBtn.Document.ContentEnd);
            string cleanedText = textRange.Text.TrimEnd('\r', '\n');

            TextBlock texteBouton = (TextBlock)btnAModifie.Content;
            if (estQuestion) 
                VueScenario.ConvertirVersTextBlockFormaté(cleanedText, texteBouton);
            else
                texteBouton.Text = cleanedText;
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
