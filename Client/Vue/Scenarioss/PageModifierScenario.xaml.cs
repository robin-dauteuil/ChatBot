using Client.Exceptions;
using Client.Model.Scenarioss;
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

            // Associer le TreeContainer à la vue-modèle
            DessinerArbreExistant();
            this.scenarioVM.TreeContainer = tcMain;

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

            DataContext = scenarioVM;

            RedessinerTousLesFonds();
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
                    // Supprimer le bouton + de la réponse si elle a un enfant
                    SupprimerBoutonAjouter(noeudReponse);

                    QuestionVersNoeud(transition.Value, noeudReponse);
                }
            }
        }

        /// <summary>
        /// Supprimer le bouton d'ajout d'un noeud
        /// </summary>
        /// <param name="noeud"></param>
        private void SupprimerBoutonAjouter(TreeNode noeud)
        {
            Grid grilleNoeud = (Grid)noeud.Content;
            Button boutonAjouter = grilleNoeud.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonAjouter");

            if (boutonAjouter != null)
            {
                grilleNoeud.Children.Remove(boutonAjouter);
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

            // Création du bouton principal qui occupe tout l'espace
            Button boutonPrincipal = new Button();
            boutonPrincipal.Tag = "boutonPrincipal";
            boutonPrincipal.Content = contenu;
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

                    // Récupérer tous les nœuds à supprimer (le nœud actuel et ses descendants)
                    var listeNoeudsASupprimer = new List<ITreeNode>();
                    CollecterNoeudsASupprimer(noeudASupprimer, listeNoeudsASupprimer);

                    // Supprimer les nœuds
                    foreach (var noeud in listeNoeudsASupprimer)
                    {
                        tcMain.Children.Remove((TreeNode)noeud);
                    }
                }

                RedessinerTousLesFonds();

                e.Handled = true; // Empêche la propagation de l'événement
            }
        }

        /// <summary>
        /// Ajoute un bouton + à un nœud parent si celui-ci est une réponse
        /// </summary>
        /// <param name="noeudASupprimer">noeud qui va être supprimé</param>
        private void RajouterBoutonPlusSiReponse(TreeNode noeudASupprimer)
        {
            TreeNode noeudParent = TreeNode.GetParentElement(noeudASupprimer);

            Grid grilleParent = noeudParent.Content as Grid;

            // Ajouter le bouton + si le parent est une réponse
            if (grilleParent.Tag.ToString() == "Reponse")
            {
                Button boutonAjouter = new Button();
                boutonAjouter.Style = (Style)FindResource("BoutonAjouter");
                boutonAjouter.Click += AjouterBouton_Click;

                grilleParent.Children.Add(boutonAjouter);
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
        /// Récupère récursivement tous les descendants d'un nœud et les ajoute à la liste spécifiée
        /// </summary>
        /// <param name="noeud">noeud de départ</param>
        /// <param name="noeudsASupprimer">liste des noeuds enfants (vide au départ)</param>
        private void CollecterNoeudsASupprimer(ITreeNode noeud, List<ITreeNode> noeudsASupprimer)
        {
            // Récupérer tous les enfants directs
            var enfantsNoeuds = noeud.TreeChildren;

            // Récursivement collecter tous les descendants
            foreach (var enfantNoeud in enfantsNoeuds)
            {
                CollecterNoeudsASupprimer(enfantNoeud, noeudsASupprimer);
            }

            // Ajouter le nœud actuel
            noeudsASupprimer.Add(noeud);
        }

        /// <summary>
        /// Bouton pour modifier le scénario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult? result = MessageBox.Show(new MessageBoxInfo
            {
                Message = "Êtes-vous sûr de vouloir modifier ce scénario ?",
                Caption = "Confirmation",
                Button = MessageBoxButton.YesNo,
                IconBrushKey = ResourceToken.AccentBrush,
                IconKey = ResourceToken.AskGeometry,
                StyleKey = "MessageBoxCustom"
            });

            if (result == MessageBoxResult.Yes && VerifierSiScenarioValide())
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
                                Caption = "Succès",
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
                                Caption = "Erreur",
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
                        Caption = "Erreur réseau",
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
                        Caption = "Erreur",
                        Button = MessageBoxButton.OK,
                        IconBrushKey = ResourceToken.AccentBrush,
                        IconKey = ResourceToken.ErrorGeometry,
                        StyleKey = "MessageBoxCustom"
                    });
                }
            }
        }

        /// <summary>
        /// Vérifie si le scénario est valide
        /// </summary>
        /// <returns></returns>
        private bool VerifierSiScenarioValide()
        {
            bool res = false;
            string message = VerifierScenario();

            if (message != "")
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = "Le scénario n'est pas valide :\n\n" + message,
                    Caption = "Erreur",
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.ErrorGeometry,
                    StyleKey = "MessageBoxCustom"
                });
            }
            else
            {
                res = true;
            }

            return res;
        }

        /// <summary>
        /// Vérifie si le scénario est valide
        /// </summary>
        /// <returns>Vide si valide, sinon contient le message d'erreur</returns>
        private string VerifierScenario()
        {
            string res = "";

            string nomScenarioValide = VerifierNomScenario();
            string questionsValides = VerifierQuestions();
            string reponsesValides = VerifierReponses();

            if (nomScenarioValide != "")
            {
                res += "  • " + nomScenarioValide + "\n";
            }
            if (questionsValides != "")
            {
                res += "  • " + questionsValides + "\n";
            }
            if (reponsesValides != "")
            {
                res += "  • " + reponsesValides + "\n";
            }

            return res;
        }

        /// <summary>
        /// Vérifie si le nom du scénario n'est pas vide
        /// </summary>
        /// <returns></returns>
        private string VerifierNomScenario()
        {
            string res = "";

            if (string.IsNullOrWhiteSpace(TxtNomScenario.Text))
            {
                res = "Le nom du scénario ne peut pas être vide.";
            }

            return res;
        }

        /// <summary>
        /// Vérifie si les questions sont valides
        /// </summary>
        /// <returns></returns>
        private string VerifierQuestions()
        {
            string res = "";

            if (!VerifierQuestionsPasVides(ObtenirNoeudRacine()))
            {
                res = "Les questions ne peuvent pas être vides.";
            }

            return res;
        }

        /// <summary>
        /// Vérifie si aucune question n'est vide
        /// </summary>
        /// <returns></returns>
        private bool VerifierQuestionsPasVides(TreeNode question)
        {
            bool res = true;

            if (RecupererTexteNoeud(question) == "- Question -") res = false;

            foreach (var noeudReponse in question.TreeChildren)
            {
                if (noeudReponse.TreeChildren.Count > 0)
                {
                    if (!VerifierQuestionsPasVides((TreeNode)noeudReponse.TreeChildren.First()))
                    {
                        res = false;
                    }
                }
            }

            return res;
        }

        /// <summary>
        /// Vérifie si les réponses sont valides
        /// </summary>
        /// <returns></returns>
        private string VerifierReponses()
        {
            string res = "";

            if (!VerifierReponsesPasIdentiques(ObtenirNoeudRacine()))
            {
                res = "Une question ne peut pas avoir 2 réponses identiques.";
            }

            return res;
        }

        /// <summary>
        /// Vérifie que 2 réponses à une question ne sont pas identiques
        /// </summary>
        /// <param name="question"></param>
        /// <returns></returns>
        private bool VerifierReponsesPasIdentiques(TreeNode question)
        {
            bool res = true;
            List<string> reponses = new List<string>();

            foreach (var noeudReponse in question.TreeChildren)
            {
                string texteReponse = RecupererTexteNoeud((TreeNode)noeudReponse);
                if (reponses.Contains(texteReponse))
                {
                    res = false;
                }
                reponses.Add(texteReponse);

                if (noeudReponse.TreeChildren.Count > 0)
                {
                    if (!VerifierReponsesPasIdentiques((TreeNode)noeudReponse.TreeChildren.First()))
                    {
                        res = false;
                    }
                }
            }

            return res;
        }

        /// <summary>
        /// Récupère le texte du noeud
        /// </summary>
        /// <param name="noeud"></param>
        /// <returns></returns>
        /// <exception cref="Exception">si le contenu du noeud n'est pas trouvé</exception>
        private string RecupererTexteNoeud(TreeNode noeud)
        {
            // Récupérer le contenu du noeud
            Grid grid = noeud.Content as Grid;
            if (grid == null)
            {
                throw new ExceptionArbre("Le contenu du noeud n'est pas un Grid");
            }

            // Chercher le bouton principal avec son Tag
            Button boutonPrincipal = grid.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonPrincipal");
            if (boutonPrincipal == null)
            {
                throw new ExceptionArbre("Le bouton principal n'a pas été trouvé");
            }

            return boutonPrincipal.Content.ToString();
        }

        /// <summary>
        /// Permet d'obtenir le noeud racine de l'arbre
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ExceptionArbre"></exception>
        private TreeNode ObtenirNoeudRacine()
        {
            TreeNode noeudRacine = tcMain.FindName(tcMain.Root) as TreeNode;

            if (noeudRacine == null)
            {
                throw new ExceptionArbre("Le noeud racine n'a pas été trouvé");
            }

            return noeudRacine;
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
                    Message = "Le scénario n'a pas été enregistré. Voulez-vous vraiment quitter ?",
                    Caption = "Confirmation",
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
