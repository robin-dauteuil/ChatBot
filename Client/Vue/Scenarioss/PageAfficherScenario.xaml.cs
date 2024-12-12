using Client.Exceptions;
using Client.Model.Scenarioss;
using Client.Reseau;
using Client.Vue.Scenarioss.ArbreScenarios;
using Client.Vue.Scenarioss.ArbreScenarios.TreeContainer;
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

            DessinerArbreExistant();
            this.scenarioVM.TreeContainer = tcMain;

            DataContext = scenarioVM;

            this.Loaded += async (s, e) =>
            {
                await DesactiverBoutonModifierSiBesoin();
            };

            RedessinerTousLesFonds();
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
                BtnModifier.Style = (Style)FindResource("BoutonModifierDesactive");
                BtnModifier.Click -= BtnModifier_Click;
                BtnModifier.ToolTip = "Ce scénario ne peut pas être modifié car il est utilisé dans une ou plusieurs conversation(s) en cours.";
            }
        }

        /// <summary>
        /// Dessiner l'arbre d'un scénario existant
        /// </summary>
        private void DessinerArbreExistant()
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
        private void QuestionVersNoeud(Question question, TreeNode parent)
        {
            // Créer le nœud
            TreeNode noeudQuestion = new TreeNode();

            // Vérifier si le parent est nul pour savoir si c'est la racine
            bool estRacine = parent == null;

            // Créer le contenu du nœud
            Grid contenuNoeudQuestion = CreerContenuNoeudQR(true, estRacine);

            // Chercher le bouton principal avec son Tag
            Button boutonPrincipal = contenuNoeudQuestion.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonPrincipal");
            if (boutonPrincipal == null)
            {
                throw new ExceptionArbre("Le bouton principal n'a pas été trouvé");
            }
            boutonPrincipal.Content = question.message;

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
                Button boutonPrincipalReponse = contenuNoeudReponse.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonPrincipal");
                if (boutonPrincipalReponse == null)
                {
                    throw new ExceptionArbre("Le bouton principal n'a pas été trouvé");
                }
                boutonPrincipalReponse.Content = transition.Key.message;
                boutonPrincipalReponse.Background = CouleursEtatReponse.ObtenirCouleurFond(transition.Key.etat);
                boutonPrincipalReponse.BorderBrush = CouleursEtatReponse.ObtenirCouleurBordure(transition.Key.etat);                

                TreeNode noeudReponse = tcMain.AddNode(contenuNoeudReponse, noeudQuestion);

                // Créer le nœud
                // Si la réponse n'est pas une transition vers une question nulle (fin du scénario)
                if (transition.Value != null)
                {
                    QuestionVersNoeud(transition.Value, noeudReponse);
                }
            }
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

            // Création du bouton principal qui occupe tout l'espace
            Button boutonPrincipal = new Button();
            boutonPrincipal.Tag = "boutonPrincipal";
            boutonPrincipal.Content = contenu;
            boutonPrincipal.Style = (Style)FindResource(nomStyle);

            // Ajout des éléments à la grille
            grillePrincipale.Children.Add(boutonPrincipal);

            return grillePrincipale;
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
                    .GroupBy(n => ObtenirProfondeurNoeud(n))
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
        /// Récupère la profondeur d'un nœud dans l'arbre
        /// </summary>
        /// <param name="noeud"></param>
        /// <returns></returns>
        private int ObtenirProfondeurNoeud(TreeNode noeud)
        {
            int profondeur = 0;
            TreeNode neoudCourant = noeud;

            // Tant qu'on n'est pas à la racine
            while (neoudCourant != null && neoudCourant.Name != tcMain.Root)
            {
                profondeur++;
                neoudCourant = TreeNode.GetParentElement(neoudCourant);
            }

            return profondeur;
        }

        /// <summary>
        /// Clic sur le bouton modifier
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            parent.Navigate(new PageModifierScenario(parent, scenariosVM, scenarioVM));
        }

        /// <summary>
        /// Clic sur le bouton pour retourner à la liste des scénarios
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnRetour_Click(object sender, RoutedEventArgs e)
        {
            this.parent.GoBack();
        }
    }
}
