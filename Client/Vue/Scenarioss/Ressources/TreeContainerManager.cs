using Client.Vue.Scenarioss.Ressources.GraphLayout;
using Client.Vue.Scenarioss.Ressources.TreeContainer;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using Client.Exceptions;
using Client.VueModel.Scenarioss;
using System.Windows.Media;

namespace Client.Vue.Scenarioss.Ressources
{
    /// <summary>
    /// Classe permettant de gérer un arbre TreeContainer
    /// </summary>
    public class TreeContainerManager
    {
        private TreeContainer.TreeContainer tcMain;

        /// <summary>
        /// Constructeur par initialisation
        /// </summary>
        /// <param name="tcMain"></param>
        public TreeContainerManager(TreeContainer.TreeContainer tcMain)
        {
            this.tcMain = tcMain;
        }

        /// <summary>
        /// Récupère la profondeur d'un nœud dans l'arbre
        /// </summary>
        /// <param name="noeud">noeud dont on veut la profondeur</param>
        /// <returns>la profondeur du noeud</returns>
        public int ObtenirProfondeurNoeud(TreeNode noeud)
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
        /// Supprime un nœud et tous ses descendants
        /// </summary>
        /// <param name="noeudASupprimer"></param>
        public void SupprimerNoeudEtDescendants(TreeNode noeudASupprimer)
        {
            // On ne peut pas supprimer le nœud racine
            if (noeudASupprimer.Name != tcMain.Root)
            {
                // Récupérer tous les nœuds à supprimer (le nœud actuel et ses descendants)
                var listeNoeudsASupprimer = new List<ITreeNode>();
                CollecterNoeudEtDescendants(noeudASupprimer, listeNoeudsASupprimer);

                // Supprimer les nœuds
                foreach (var noeud in listeNoeudsASupprimer)
                {
                    tcMain.Children.Remove((TreeNode)noeud);
                }
            }
        }

        /// <summary>
        /// Récupère récursivement tous les descendants d'un nœud et les ajoute à la liste spécifiée
        /// </summary>
        /// <param name="noeud">noeud de départ</param>
        /// <param name="noeudsCollectes">liste des noeuds enfants (vide au départ)</param>
        public static void CollecterNoeudEtDescendants(ITreeNode noeud, List<ITreeNode> noeudsCollectes)
        {
            // Récupérer tous les enfants directs
            var enfantsNoeuds = noeud.TreeChildren;

            // Récursivement collecter tous les descendants
            foreach (var enfantNoeud in enfantsNoeuds)
            {
                CollecterNoeudEtDescendants(enfantNoeud, noeudsCollectes);
            }

            // Ajouter le nœud actuel
            noeudsCollectes.Add(noeud);
        }

        /// <summary>
        /// Permet de récupérer tous les nœuds de l'arbre
        /// </summary>
        /// <returns></returns>
        public List<TreeNode> CollecterTousNoeuds()
        {
            return tcMain.Children.OfType<TreeNode>().ToList();
        }

        /// <summary>
        /// Récupère le texte du noeud
        /// </summary>
        /// <param name="noeud"></param>
        /// <returns></returns>
        /// <exception cref="Exception">si le contenu du noeud n'est pas trouvé</exception>
        public static string? RecupererTexteNoeud(TreeNode noeud)
        {
            // Récupérer le contenu du noeud
            Grid? grid = noeud.Content as Grid;
            if (grid == null)
            {
                throw new ExceptionArbre(Client.Ressources.Strings.erreurNoeudPasGrid);
            }

            // Chercher le bouton principal avec son Tag
            Button? boutonPrincipal = grid.Children.OfType<Button>().FirstOrDefault(b => b.Tag?.ToString() == "boutonPrincipal");
            if (boutonPrincipal == null)
            {
                throw new ExceptionArbre(Client.Ressources.Strings.erreurArbreBtnPrincipal);
            }

            TextBlock textBlockBoutonPrincipal = (TextBlock)boutonPrincipal.Content;

            return textBlockBoutonPrincipal.Text;
        }

        /// <summary>
        /// Récupère la couleur de fond du noeud
        /// </summary>
        /// <param name="noeud"></param>
        /// <returns></returns>
        /// <exception cref="ExceptionArbre">si le contenu du noeud n'est pas trouvé</exception>
        public static SolidColorBrush RecupererCouleurFondNoeud(TreeNode noeud)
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

            Console.WriteLine(boutonPrincipal.Background);

            return boutonPrincipal.Background as SolidColorBrush;
        }

        /// <summary>
        /// Permet d'obtenir le noeud racine de l'arbre
        /// </summary>
        /// <returns></returns>
        /// <exception cref="ExceptionArbre">se lève si le noeud racine n'est pas trouvé</exception>
        public TreeNode ObtenirNoeudRacine()
        {
            TreeNode? noeudRacine = tcMain.FindName(tcMain.Root) as TreeNode;

            if (noeudRacine == null)
            {
                throw new ExceptionArbre(Client.Ressources.Strings.erreurRacine);
            }

            return noeudRacine;
        }
    }
}
