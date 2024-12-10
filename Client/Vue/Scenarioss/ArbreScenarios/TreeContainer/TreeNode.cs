using System.DirectoryServices.ActiveDirectory;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Client.Vue.Scenarioss.ArbreScenarios.GraphLayout;

namespace Client.Vue.Scenarioss.ArbreScenarios.TreeContainer
{

    /// <summary>
    /// Représente un nœud dans un conteneur d'arbre, capable de gérer des enfants et des relations hiérarchiques.
    /// </summary>
    public class TreeNode : ContentControl, ITreeNode
    {
        #region Dependency Properties
        #region Collapsed
        /// <summary>
        /// Déclare une propriété de dépendance indiquant si un nœud est replié ou non.
        /// </summary>
        public static readonly DependencyProperty CollapsedProperty =
            DependencyProperty.Register(
                "Collapsed",
                typeof(bool),
                typeof(TreeNode),
                new FrameworkPropertyMetadata(
                    false,
                    FrameworkPropertyMetadataOptions.AffectsMeasure |
                    FrameworkPropertyMetadataOptions.AffectsArrange |
                    FrameworkPropertyMetadataOptions.AffectsParentMeasure |
                    FrameworkPropertyMetadataOptions.AffectsParentArrange |
                    FrameworkPropertyMetadataOptions.AffectsRender |
                    0,
                    CollapsePropertyChange,
                    CollapsePropertyCoerce,
                    true
                ),
                null
            );

        private static object CollapsePropertyCoerce(DependencyObject d, object value)
        {
            TreeNode tn = (TreeNode)d;
            bool fCollapsed = (bool)value;
            if (!tn.Collapsible)
            {
                fCollapsed = false;
            }
            return fCollapsed;
        }

        static public void CollapsePropertyChange(DependencyObject o, DependencyPropertyChangedEventArgs e)
        {
            TreeNode tn = o as TreeNode;
            if (tn != null && tn.Collapsible)
            {
                bool fCollapsed = (bool)e.NewValue;
                foreach (TreeNode tnCur in LayeredTreeDraw.VisibleDescendants<TreeNode>(tn))
                {
                    tnCur.Visibility = fCollapsed ? Visibility.Hidden : Visibility.Visible;
                }
            }
        }


        /// <summary>
        /// Obtient ou définit une valeur indiquant si le nœud est replié.
        /// </summary>
        public bool Collapsed
        {
            get { return (bool)GetValue(CollapsedProperty); }
            set { SetValue(CollapsedProperty, value); }
        }
        #endregion

        #region Collapsible
        public static readonly DependencyProperty CollapsibleProperty =
            DependencyProperty.Register(
                "Collapsible",
                typeof(bool),
                typeof(TreeNode),
                new FrameworkPropertyMetadata(
                    true,
                    FrameworkPropertyMetadataOptions.AffectsMeasure |
                    FrameworkPropertyMetadataOptions.AffectsArrange |
                    FrameworkPropertyMetadataOptions.AffectsParentMeasure |
                    FrameworkPropertyMetadataOptions.AffectsParentArrange |
                    FrameworkPropertyMetadataOptions.AffectsRender |
                    0,
                    CollapsiblePropertyChange,
                    null,
                    true
                ),
                null
            );

        static public void CollapsiblePropertyChange(DependencyObject o, DependencyPropertyChangedEventArgs e)
        {
            TreeNode tn = o as TreeNode;
            if ((bool)e.NewValue == false && tn != null)
            {
                tn.Collapsed = false;
            }
        }


        /// <summary>
        /// Obtient ou définit une valeur indiquant si le nœud peut être replié.
        /// </summary>
        public bool Collapsible
        {
            get { return (bool)GetValue(CollapsibleProperty); }
            set { SetValue(CollapsibleProperty, value); }
        }
        #endregion

        #region TreeParent

        /// <summary>
        /// Déclare une propriété de dépendance indiquant le parent d'un nœud dans l'arbre.
        /// </summary>
        public static readonly DependencyProperty TreeParentProperty =
            DependencyProperty.Register(
                "TreeParent",
                typeof(string),
                typeof(TreeNode),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.AffectsMeasure |
                    FrameworkPropertyMetadataOptions.AffectsArrange |
                    FrameworkPropertyMetadataOptions.AffectsParentMeasure |
                    FrameworkPropertyMetadataOptions.AffectsParentArrange |
                    FrameworkPropertyMetadataOptions.AffectsRender |
                    0,
                    null,
                    null,
                    true
                ),
                null
            );


        /// <summary>
        /// Récupère le parent d'un nœud donné.
        /// </summary>
        /// <param name="tn">Le nœud dont le parent doit être récupéré.</param>
        /// <returns>Le parent du nœud ou null si aucun parent n'est trouvé.</returns>
        public static TreeNode GetParentElement(TreeNode tn)
        {
            TreeContainer tc = tn?.Parent as TreeContainer;
            string strParent = tn?.TreeParent;
            TreeNode tnParent = null;

            if (tc != null && strParent != null)
            {
                tnParent = tc.FindName(strParent) as TreeNode;
            }

            return tnParent;
        }


        /// <summary>
        /// Obtient ou définit le nom du parent du nœud dans l'arbre.
        /// </summary>
        public string TreeParent
        {
            get { return (string)GetValue(TreeParentProperty); }
            set { SetValue(TreeParentProperty, value); }
        }
        #endregion
        #endregion

        #region Constructors

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="TreeNode"/>.
        /// </summary>
        public TreeNode()
        {
            TreeChildren = new TreeNodeGroup();
            Background = Brushes.Transparent;
        }

        static TreeNode()
        {
        }
        #endregion

        #region Parenting
        internal void ClearParent()
        {
            TreeChildren = new TreeNodeGroup();
        }

        internal bool SetParent()
        {
            bool result = false;
            TreeNode tn = GetParentElement(this);
            if(tn != null)
            {
                tn.TreeChildren.Add(this);
                result = true;
            }
            return result;
        }
        #endregion

        #region ITreeNode Members


        private object _privateNodeInfo;

        /// <summary>
        /// Information privée associée à ce noeud.
        /// </summary>
        public object PrivateNodeInfo 
        {
            get { return _privateNodeInfo; }
            set {  _privateNodeInfo = value; }
        }

        /// <summary>
        /// Groupe contenant les enfants du nœud actuel.
        /// </summary>
        public TreeNodeGroup TreeChildren { get; private set; }

        internal Size NodeSize()
        {
            return DesiredSize;
        }

        /// <summary>
        /// Hauteur du nœud.
        /// </summary>
        public double TreeHeight
        {
            get
            {
                return NodeSize().Height;
            }
        }


        /// <summary>
        /// Largeur du nœud.
        /// </summary>
        public double TreeWidth
        {
            get
            {
                return NodeSize().Width;
            }
        }
        #endregion


        /// <summary>
        /// Récupère la profondeur d'un nœud dans l'arbre
        /// </summary>
        /// <param name="noeud">calculer la profondeur de ce noeud</param>
        /// <returns>int profondeur</returns>
        public int ObtenirProfondeurNoeud(TreeNode noeud, TreeContainer tc)
        {
            int profondeur = 0;
            TreeNode neoudCourant = noeud;

            // Tant qu'on n'est pas à la racine
            while (neoudCourant != null && neoudCourant.Name != tc.Root)
            {
                profondeur++;
                neoudCourant = TreeNode.GetParentElement(neoudCourant);
            }

            return profondeur;
        }

        /// <summary>
        /// Récupère la profondeur de ce nœud dans l'arbre
        /// </summary>
        /// <returns> int profondeur</returns>
        public int ObtenirProfondeurNoeud()
        {
            return ObtenirProfondeurNoeud(this, (TreeContainer)Parent);
        }


        /// <summary>
        /// Récupère récursivement tous les descendants d'un nœud et les ajoute à la liste spécifiée
        /// </summary>
        /// <param name="noeud">noeud de départ</param>
        /// <param name="noeudsASupprimer">liste des noeuds enfants (vide au départ)</param>
        public List<ITreeNode> CollecterNoeudsASupprimer(ITreeNode noeud)
        {

            List<ITreeNode> noeudsASupprimer = new List<ITreeNode>();
            // Récupérer tous les enfants directs
            var enfantsNoeuds = noeud.TreeChildren;

            // Récursivement collecter tous les descendants
            foreach (var enfantNoeud in enfantsNoeuds)
            {
                noeudsASupprimer.AddRange(CollecterNoeudsASupprimer(enfantNoeud));
            }

            // Ajouter le nœud actuel
            noeudsASupprimer.Add(noeud);
            return noeudsASupprimer;
        }


        
    }
}
