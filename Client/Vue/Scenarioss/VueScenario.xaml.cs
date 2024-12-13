using Client.Exceptions;
using Client.Model.Scenarioss;
using Client.Vue.Scenarioss.Ressources;
using Client.Vue.Scenarioss.Ressources.GraphLayout;
using Client.Vue.Scenarioss.Ressources.TreeContainer;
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
    /// Logique d'interaction pour VueScenario.xaml
    /// </summary>
    public partial class VueScenario : UserControl
    {
        private ScenariosVM scenariosVM;
        private ScenarioVM scenarioVM;
        private TreeContainerManager tcManager;

        // Évènement de clic sur le bouton retour
        public event EventHandler? ClicBtnRetour;

        // Évènement de clic sur le bouton enregistrer
        public event EventHandler? ClicBtnEnregistrer;

        /// <summary>
        /// Constructeur par initialisation
        /// </summary>
        /// <param name="scenariosVM"></param>
        /// <param name="scenarioVM"></param>
        public VueScenario(ScenariosVM scenariosVM, ScenarioVM scenarioVM)
        {
            InitializeComponent();

            this.scenariosVM = scenariosVM;
            this.scenarioVM = scenarioVM;
            this.tcManager = new TreeContainerManager(tcMain);

            this.scenarioVM.TreeContainer = tcMain;

            DataContext = scenarioVM;
        }

        /// <summary>
        /// Clic sur le bouton retour
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnRetour_Click(object sender, RoutedEventArgs e)
        {
            ClicBtnRetour?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Clic sur le bouton enregistrer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            ClicBtnEnregistrer?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Permet d'initialiser l'arbre pour la création d'un scénario
        /// </summary>
        public void InitialiserCreer()
        {
            // Créer le bouton racine
            Grid contenuRacine = CreerContenuNoeudQR(true, true);
            TreeNode noeudRacine = tcMain.AddRoot(contenuRacine, "noeudRacine");
            tcMain.Root = "noeudRacine";

            RedessinerTousLesFonds();
        }

        /// <summary>
        /// Permet d'initialiser l'arbre pour la modification d'un scénario
        /// </summary>
        public void InitialiserModifier()
        {
            DessinerArbreExistant();

            RedessinerTousLesFonds();
        }

        /// <summary>
        /// Permet d'initialiser l'arbre pour l'affichage d'un scénario
        /// </summary>
        public void InitialiserAfficher()
        {
            DessinerArbreExistant();

            DesactiverArbre();

            RedessinerTousLesFonds();
        }

        /// <summary>
        /// Désactive tous les noeuds de l'arbre (pour affichage)
        /// </summary>
        private void DesactiverArbre()
        {
            var listeNoeuds = tcManager.CollecterTousNoeuds();

            foreach (TreeNode noeud in listeNoeuds)
            {
                SupprimerBoutonAjouter(noeud);
                SupprimerBoutonSupprimer(noeud);

                Grid grilleNoeud = (Grid)noeud.Content;
                Button? boutonPrincipal = grilleNoeud.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonPrincipal");
                if (boutonPrincipal != null) boutonPrincipal.IsEnabled = false;
            }
        }

        /// <summary>
        /// Gère le clic sur le nom du scénario pour permettre l'édition du texte
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les données de l'événement</param>
        private void NomScenario_Click(object sender, MouseButtonEventArgs e)
        {
            TextBox textBox = (TextBox)sender;

            if (textBox.IsReadOnly)
            {
                // Rendre la TextBox éditable et changer le curseur
                textBox.IsReadOnly = false;
                textBox.Cursor = Cursors.IBeam;
                textBox.Focus();

                Dispatcher.BeginInvoke(new Action(() =>
                {
                    textBox.Select(textBox.Text.Length, 0);
                }), DispatcherPriority.Input);
            }
        }

        /// <summary>
        /// Gère la perte de focus de la TextBox du nom du scénario
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les données de l'événement</param>
        private void TxtNomScenario_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = (TextBox)sender;

            // Réinitialiser la sélection, rendre la TextBox non éditable et changer le curseur
            textBox.SelectionStart = 0;
            textBox.IsReadOnly = true;
            textBox.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// Gère l'appui sur une touche dans la TextBox du nom du scénario
        /// </summary>
        /// <param name="sender">L'objet qui a déclenché l'événement</param>
        /// <param name="e">Les données de l'événement</param>
        private void TxtNomScenario_KeyDown(object sender, KeyEventArgs e)
        {
            // Si la touche appuyée est "Enter", retirer le focus de la TextBox
            if (e.Key == Key.Enter)
            {
                FocusManager.SetFocusedElement(FocusManager.GetFocusScope((TextBox)sender), null);
                Keyboard.ClearFocus();
            }
        }

        /// <summary>
        /// Clic sur le bouton principal d'un noeud pour modifier le texte de celui-ci
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ModifierBouton_Click(object sender, RoutedEventArgs e)
        {
            Button boutonPrincipal = (Button)sender;

            Grid grilleParent = (Grid)boutonPrincipal.Parent;
            bool estQuestion = grilleParent.Tag.ToString() == "Question";

            FenetreModifierTexte fenetreModificationTexte = new FenetreModifierTexte(boutonPrincipal, estQuestion);
            fenetreModificationTexte.ShowDialog();
        }

        /// <summary>
        /// Clic sur le bouton d'ajout pour ajouter un nouveau noeud enfant
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AjouterBouton_Click(object sender, RoutedEventArgs e)
        {
            Button boutonAjouter = (Button)sender;
            Grid grilleParent = (Grid)boutonAjouter.Parent;
            TreeNode noeudParent = (TreeNode)grilleParent.Parent;

            Grid nouveauContenu = CreerContenuNoeud(noeudParent);
            tcMain.AddNode(nouveauContenu, noeudParent);

            // Supprimer le bouton + si le parent est une réponse
            if (grilleParent.Tag.ToString() == "Reponse")
            {
                grilleParent.Children.Remove(boutonAjouter);
            }

            RedessinerTousLesFonds();

            e.Handled = true; // Empêche la propagation de l'événement
        }

        /// <summary>
        /// Click sur le bouton de suppression d'un noeud pour le supprimer ainsi que tous ses descendants
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SupprimerBouton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult? result = MessageBox.Show(new MessageBoxInfo
            {
                Message = "Voulez-vous vraiment supprimer ce noeud et tous ses descendants ?",
                Caption = "Confirmation",
                Button = MessageBoxButton.YesNo,
                IconBrushKey = ResourceToken.AccentBrush,
                IconKey = ResourceToken.AskGeometry,
                StyleKey = "MessageBoxCustom"
            });

            if (result == MessageBoxResult.Yes)
            {
                Button boutonSupprimer = (Button)sender;
                Grid grilleParent = (Grid)boutonSupprimer.Parent;
                TreeNode noeudASupprimer = (TreeNode)grilleParent.Parent;

                // On ne peut pas supprimer le nœud racine
                if (noeudASupprimer.Name != tcMain.Root)
                {
                    // Vérifier si le bouton + doit être ajouté à son parent
                    RajouterBoutonPlusSiReponse(noeudASupprimer);

                    // Supprimer les nœuds
                    this.tcManager.SupprimerNoeudEtDescendants(noeudASupprimer);
                }

                RedessinerTousLesFonds();

                e.Handled = true; // Empêche la propagation de l'événement
            }
        }

        /// <summary>
        /// Dessiner l'arbre d'un scénario existant
        /// </summary>
        public void DessinerArbreExistant()
        {
            QuestionVersNoeud(scenarioVM.QuestionInitiale, null);
        }

        /// <summary>
        /// Permet de convertir une arborescence de Questions en une arborescence de TreeNodes
        /// </summary>
        /// <param name="question">question initiale</param>
        /// <param name="estRacine">vrai si c'est la racine</param>
        /// <returns></returns>
        /// <exception cref="Exception">se lève si le bouton principal n'est pas trouvé dans le contenu d'un noeud</exception>
        private void QuestionVersNoeud(Question question, TreeNode? parent)
        {
            // Créer le nœud
            TreeNode noeudQuestion = new TreeNode();

            // Vérifier si le parent est nul pour savoir si c'est la racine
            bool estRacine = parent == null;

            // Créer le contenu du nœud
            Grid contenuNoeudQuestion = CreerContenuNoeudQR(true, estRacine);

            // Chercher le bouton principal avec son Tag
            Button? boutonPrincipal = contenuNoeudQuestion.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonPrincipal");
            if (boutonPrincipal == null)
            {
                throw new ExceptionArbre("Le bouton principal n'a pas été trouvé");
            }

            // Ajouter le texte formaté de la question
            TextBlock texteBoutonQuestion = (TextBlock)boutonPrincipal.Content;
            ConvertirVersTextBlockFormaté(question.message, texteBoutonQuestion);

            if (estRacine)
            {
                noeudQuestion = tcMain.AddRoot(contenuNoeudQuestion, "noeudRacine");
                tcMain.Root = "noeudRacine";
            }
            else
            {
                noeudQuestion = tcMain.AddNode(contenuNoeudQuestion, parent);
            }

            // Créer les nœuds enfants qui sont des réponses
            foreach (var transition in question.transitions)
            {
                // Créer le contenu du nœud
                Grid contenuNoeudReponse = CreerContenuNoeudQR(false);

                // Chercher le bouton principal avec son Tag
                Button? boutonPrincipalReponse = contenuNoeudReponse.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonPrincipal");
                if (boutonPrincipalReponse == null)
                {
                    throw new ExceptionArbre("Le bouton principal n'a pas été trouvé");
                }
                // Ajouter le texte de la réponse
                TextBlock texteBoutonReponse = (TextBlock)boutonPrincipalReponse.Content;
                texteBoutonReponse.Text = transition.Key.message;

                boutonPrincipalReponse.Background = CouleursEtatReponse.ObtenirCouleurFond(transition.Key.etat);
                boutonPrincipalReponse.BorderBrush = CouleursEtatReponse.ObtenirCouleurBordure(transition.Key.etat);

                TreeNode noeudReponse = tcMain.AddNode(contenuNoeudReponse, noeudQuestion);

                // Créer le nœud
                // Si la réponse n'est pas une transition vers une question nulle (fin du scénario)
                if (transition.Value != null)
                {
                    // Supprimer le bouton + de la réponse si elle a un enfant
                    SupprimerBoutonAjouter(noeudReponse);

                    QuestionVersNoeud(transition.Value, noeudReponse);
                }
            }
        }

        /// <summary>
        /// Créer le contenu du neoud suivant en fonction du type de noeud actuel
        /// </summary>
        /// <param name="noeud">noeud actuel</param>
        /// <returns></returns>
        private Grid CreerContenuNoeud(TreeNode noeud)
        {
            Grid grilleNoeud = (Grid)noeud.Content;

            bool estQuestion = grilleNoeud.Tag.ToString() == "Question";

            // Si le nœud actuel est une question, ajouter une réponse et inversement
            return CreerContenuNoeudQR(!estQuestion);
        }

        /// <summary>
        /// Créer le contenu d'un nœud de type question ou réponse
        /// </summary>
        /// <param name="estQuestion">Vrai si on veut créer le contenu d'un noeud question, sinon reponse</param>
        /// <param name="estRacine">Vrai si on veut créer le contenu du noeud racine, faux par défaut</param>
        /// <returns></returns>
        private Grid CreerContenuNoeudQR(bool estQuestion, bool estRacine = false)
        {
            string tag = "Question";
            string contenu = "- Question -";
            string nomStyle = "BoutonQuestion";

            if (!estQuestion)
            {
                tag = "Reponse";
                contenu = "- Réponse -";
                nomStyle = "BoutonReponse";
            }

            // Création du conteneur principal
            Grid grillePrincipale = new Grid();
            grillePrincipale.Margin = new Thickness(5);
            grillePrincipale.Tag = tag;

            // Ajouter le gestionnaire de l'événement SizeChanged pour que le
            // TreeContainer se redessine correctement quand la taille du bouton change
            grillePrincipale.SizeChanged += (s, e) =>
            {
                tcMain.InvalidateVisual();
                tcMain.InvalidateMeasure();
                tcMain.InvalidateArrange();

                RedessinerTousLesFonds();
            };

            // Création du TextBlock pour le contenu du bouton
            TextBlock texteBoutonPrincipal = new TextBlock();
            texteBoutonPrincipal.TextWrapping = TextWrapping.Wrap;
            texteBoutonPrincipal.Text = contenu;

            // Création du bouton principal qui occupe tout l'espace
            Button boutonPrincipal = new Button();
            boutonPrincipal.Tag = "boutonPrincipal";
            boutonPrincipal.Content = texteBoutonPrincipal;
            boutonPrincipal.Style = (Style)FindResource(nomStyle);
            boutonPrincipal.Click += ModifierBouton_Click;

            // Création du bouton de suppression
            Button boutonSupprimer = new Button();
            boutonSupprimer.Tag = "boutonSupprimer";
            boutonSupprimer.Style = (Style)FindResource("BoutonSupprimer");
            boutonSupprimer.Click += SupprimerBouton_Click;

            // Création du bouton d'ajout
            Button boutonAjouter = new Button();
            boutonAjouter.Tag = "boutonAjouter";
            boutonAjouter.Style = (Style)FindResource("BoutonAjouter");
            boutonAjouter.Click += AjouterBouton_Click;

            // Ajout des éléments à la grille
            grillePrincipale.Children.Add(boutonPrincipal);
            grillePrincipale.Children.Add(boutonAjouter);

            // Ajouter le bouton de suppression si ce n'est pas le nœud racine
            if (!estRacine)
            {
                grillePrincipale.Children.Add(boutonSupprimer);
            }

            return grillePrincipale;
        }

        /// <summary>
        /// Ajoute un bouton + à un nœud parent si celui-ci est une réponse
        /// </summary>
        /// <param name="noeudASupprimer">noeud qui va être supprimé</param>
        private void RajouterBoutonPlusSiReponse(TreeNode noeudASupprimer)
        {
            TreeNode noeudParent = TreeNode.GetParentElement(noeudASupprimer);

            Grid? grilleParent = noeudParent.Content as Grid;

            // Ajouter le bouton + si le parent est une réponse
            if (grilleParent != null && grilleParent.Tag.ToString() == "Reponse")
            {
                Button boutonAjouter = new Button();
                boutonAjouter.Style = (Style)FindResource("BoutonAjouter");
                boutonAjouter.Click += AjouterBouton_Click;

                grilleParent.Children.Add(boutonAjouter);
            }
        }

        /// <summary>
        /// Permet de formater un textblock avec des marqueurs à mettre en gras
        /// </summary>
        /// <param name="texte">texte contenant potentiellement des marqueurs à mettre en gras ({nom}, {prénom})</param>
        /// <param name="textBlockAModifier">textblock à modifier</param>
        /// <returns>un textblock avec le texte de départ et les marqueurs en gras (s'il y en a)</returns>
        public static void ConvertirVersTextBlockFormaté(string texte, TextBlock textBlockAModifier)
        {
            // Liste des marqueurs à mettre en gras
            var marqueursGras = new List<string>
            {
                "{nom}",
                "{prénom}"
            };

            // Mise à jour de la propriété Text
            textBlockAModifier.Text = texte;

            textBlockAModifier.Inlines.Clear();
            int indexCourant = 0;

            while (indexCourant < texte.Length)
            {
                // Chercher la prochaine occurrence de {
                int debutAccolade = texte.IndexOf('{', indexCourant);

                if (debutAccolade == -1)
                {
                    // Plus de marqueur, ajouter le reste du texte
                    textBlockAModifier.Inlines.Add(new Run(texte.Substring(indexCourant)));
                    break;
                }

                // Ajouter le texte avant le marqueur
                if (debutAccolade > indexCourant)
                {
                    textBlockAModifier.Inlines.Add(new Run(texte.Substring(indexCourant, debutAccolade - indexCourant)));
                }

                // Chercher la fin du marqueur }
                int finAccolade = texte.IndexOf('}', debutAccolade);
                if (finAccolade == -1)
                {
                    // Pas de } trouvé, traiter le reste comme du texte normal
                    textBlockAModifier.Inlines.Add(new Run(texte.Substring(debutAccolade)));
                    break;
                }

                // Extraire le contenu entre les accolades
                string marqueur = texte.Substring(debutAccolade, finAccolade - debutAccolade + 1);

                // Vérifier si c'est un marqueur valide
                if (marqueursGras.Contains(marqueur, StringComparer.OrdinalIgnoreCase))
                {
                    // Ajouter le marqueur en gras
                    textBlockAModifier.Inlines.Add(new Run(marqueur)
                    {
                        FontWeight = FontWeights.Bold
                    });
                }
                else
                {
                    // Ce n'est pas un marqueur valide, l'ajouter tel quel
                    textBlockAModifier.Inlines.Add(new Run(marqueur));
                }

                indexCourant = finAccolade + 1;
            }
        }

        /// <summary>
        /// Redessine tous les fonds des niveaux de l'arbre
        /// </summary>
        private void RedessinerTousLesFonds()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                // Supprimer les anciens fonds
                var fondsASupprimer = grillePrincipale.Children.OfType<Grid>()
                    .Where(s => s.Tag?.ToString() == "grille_fond")
                    .ToList();
                foreach (var fond in fondsASupprimer)
                {
                    grillePrincipale.Children.Remove(fond);
                }

                // Dessiner un fond pour chaque niveau de profondeur
                var noeudParProfondeur = tcMain.Children.OfType<TreeNode>()
                    .GroupBy(n => this.tcManager.ObtenirProfondeurNoeud(n))
                    .OrderBy(g => g.Key);

                int profondeurMax = noeudParProfondeur.Max(g => g.Key);

                foreach (var groupe in noeudParProfondeur)
                {
                    // Choisir le nœud le plus grand du groupe pour dessiner le fond
                    var noeudChoisi = groupe.MaxBy(noeud => noeud.DesiredSize.Height);

                    int profondeur = groupe.Key;

                    if (noeudChoisi != null)
                    {
                        // On marque la fin de l'arbre si on est à la profondeur maximale sauf pour la première question
                        if (profondeur == profondeurMax && profondeurMax != 0)
                        {
                            DessinerFond(noeudChoisi, profondeur, true);
                        }
                        else
                        {
                            DessinerFond(noeudChoisi, profondeur);
                        }
                    }
                }
            }), System.Windows.Threading.DispatcherPriority.Loaded);
        }

        /// <summary>
        /// Dessine le fond pour chaque niveau de profondeur
        /// </summary>
        /// <param name="noeud">noeud référence pour dessiner le fond</param>
        /// <param name="profondeur">profondeur du noeud</param>
        /// <param name="fin">vrai si c'est le dernier niveau</param>
        private void DessinerFond(TreeNode noeud, int profondeur, bool fin = false)
        {
            // On récupère la position du noeud et sa hauteur pour trouver la hauteur du fond
            double positionNoeud = tcMain.GetNodeY(noeud);
            double hauteurNoeud = noeud.DesiredSize.Height;
            double hauteurFond = hauteurNoeud + tcMain.VerticalBuffer;

            // On récupère la grille du noeud pour savoir si c'est une question ou une réponse grâce au tag
            Grid grilleNoeud = (Grid)noeud.Content;

            // Création de la grille du fond
            Grid grilleFond = new Grid();
            ColumnDefinition col1 = new ColumnDefinition();
            col1.Width = new GridLength(100);
            ColumnDefinition col2 = new ColumnDefinition();
            col2.Width = new GridLength(1, GridUnitType.Star);
            grilleFond.ColumnDefinitions.Add(col1);
            grilleFond.ColumnDefinitions.Add(col2);
            // Propriétés de la grille du fond
            Panel.SetZIndex(grilleFond, -1);
            grilleFond.VerticalAlignment = VerticalAlignment.Top;
            grilleFond.Margin = new Thickness(0, positionNoeud, 0, 0);
            grilleFond.Height = hauteurFond;
            Grid.SetColumnSpan(grilleFond, 2);
            grilleFond.Tag = "grille_fond"; // Identifier le fond

            // Création du fond gauche
            // Création du TextBlock
            TextBlock fondGauche = new TextBlock();
            Panel.SetZIndex(fondGauche, -1);
            fondGauche.Text = "Question " + ((int)profondeur / 2 + 1);
            fondGauche.FontSize = 12;
            fondGauche.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#005A9E"));
            fondGauche.FontWeight = FontWeights.Bold;
            fondGauche.Background = Brushes.Transparent;
            if (grilleNoeud.Tag.ToString() == "Reponse")
            {
                fondGauche.Text = "Réponse " + ((int)profondeur / 2 + 1);
                fondGauche.Foreground = Brushes.Black;
            }
            if (fin)
            {
                fondGauche.Text += "\n(Fin)";
            }
            fondGauche.VerticalAlignment = VerticalAlignment.Center;
            fondGauche.HorizontalAlignment = HorizontalAlignment.Center;
            fondGauche.TextAlignment = TextAlignment.Center;

            // Création d'une Grid pour centrer le TextBlock
            Grid centeredGrid = new Grid();
            centeredGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#c4def1"));
            if (grilleNoeud.Tag.ToString() == "Reponse")
            {
                centeredGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e1e1e1"));
            }
            centeredGrid.VerticalAlignment = VerticalAlignment.Stretch;
            centeredGrid.HorizontalAlignment = HorizontalAlignment.Stretch;
            centeredGrid.SetValue(Grid.ColumnProperty, 0);
            // Ajout du TextBlock dans la Grid
            centeredGrid.Children.Add(fondGauche);
            // Ajout de la Grid dans la grille principale
            grilleFond.Children.Add(centeredGrid);

            // Création du fond droit
            Rectangle fondDroit = new Rectangle();
            Panel.SetZIndex(fondDroit, -1);
            fondDroit.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#d9eaf6"));
            if (grilleNoeud.Tag.ToString() == "Reponse")
            {
                fondDroit.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ececec"));
            }
            fondDroit.SetValue(Grid.ColumnProperty, 1);
            // Ajout du Rectangle dans la grille principale
            grilleFond.Children.Add(fondDroit);

            // Ajout de la grille du fond à la grille principale
            grillePrincipale.Children.Add(grilleFond);
        }

        /// <summary>
        /// Supprimer le bouton d'ajout d'un noeud
        /// </summary>
        /// <param name="noeud"></param>
        public void SupprimerBoutonAjouter(TreeNode noeud)
        {
            Grid grilleNoeud = (Grid)noeud.Content;
            Button? boutonAjouter = grilleNoeud.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonAjouter");

            if (boutonAjouter != null)
            {
                grilleNoeud.Children.Remove(boutonAjouter);
            }
        }

        /// <summary>
        /// Supprimer le bouton de suppression d'un noeud
        /// </summary>
        /// <param name="noeud"></param>
        public void SupprimerBoutonSupprimer(TreeNode noeud)
        {
            Grid grilleNoeud = (Grid)noeud.Content;
            Button? boutonSupprimer = grilleNoeud.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonSupprimer");

            if (boutonSupprimer != null)
            {
                grilleNoeud.Children.Remove(boutonSupprimer);
            }
        }

        /// <summary>
        /// Vérifie si le scénario est valide
        /// </summary>
        /// <returns>Vide si valide, sinon contient le message d'erreur</returns>
        public string VerifierScenario()
        {
            return ScenarioValidateur.VerifierScenario(this.tcManager, TxtNomScenario.Text);
        }
    }
}
