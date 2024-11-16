using GraphLayout;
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
using TreeContainer;

namespace Client.Vue.Scenarios
{
    /// <summary>
    /// Logique d'interaction pour PageCreationScenario.xaml
    /// </summary>
    public partial class PageCreationScenario : Page
    {
        private Frame parent;

        public PageCreationScenario(Frame parent)
        {
            InitializeComponent();
            this.parent = parent;

            // Créer le bouton racine
            Grid contenuRacine = CreerContenuNoeudQR(true, true);
            TreeNode noeudRacine = tcMain.AddRoot(contenuRacine, "noeudRacine");
            tcMain.Root = "noeudRacine";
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
            };

            // Création du bouton principal qui occupe tout l'espace
            Button boutonPrincipal = new Button();
            boutonPrincipal.Content = contenu;
            boutonPrincipal.Style = (Style)FindResource(nomStyle);
            boutonPrincipal.Click += ModifierBouton_Click;

            // Création du bouton de suppression
            Button boutonSupprimer = new Button();
            boutonSupprimer.Content = "X";
            boutonSupprimer.Style = (Style)FindResource("BoutonSupprimer");
            boutonSupprimer.Click += SupprimerBouton_Click;

            // Création du bouton d'ajout
            Button boutonAjouter = new Button();
            boutonAjouter.Style = (Style)FindResource("BoutonAjouter");
            boutonAjouter.Click += AjouterBouton_Click;

            // Ajout des éléments à la grille
            grillePrincipale.Children.Add(boutonPrincipal);
            grillePrincipale.Children.Add(boutonAjouter);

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

            FenetreModifierTexte fenetreModificationTexte = new FenetreModifierTexte(boutonPrincipal);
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

            if (grilleParent.Tag.ToString() == "Reponse")
            {
                grilleParent.Children.Remove(boutonAjouter);
            }

            e.Handled = true; // Empêche la propagation de l'événement
        }

        /// <summary>
        /// Click sur le bouton de suppression d'un noeud pour le supprimer ainsi que tous ses descendants
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SupprimerBouton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Voulez-vous vraiment supprimer ce noeud et tous ses descendants ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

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

            if (grilleParent.Tag.ToString() == "Reponse")
            {
                Button boutonAjouter = new Button();
                boutonAjouter.Style = (Style)FindResource("BoutonAjouter");
                boutonAjouter.Click += AjouterBouton_Click;

                grilleParent.Children.Add(boutonAjouter);
            }
        }

        /// <summary>
        /// Récupère récursivement tous les descendants d'un nœud et les ajoute à la liste spécifiée
        /// </summary>
        /// <param name="noeud">noeud de départ</param>
        /// <param name="noeudsASupprimer">liste des neouds enfants (vide au départ)</param>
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
    }
}
