using Client.Model.Scenarioss;
using Client.Vue.Scenarioss.Ressources.TreeContainer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;
using System.ComponentModel;
using Client.Exceptions;
using System.Windows.Media;
using Client.Vue.Scenarioss.ArbreScenarios;
using Client.Vue.Scenarioss.Ressources;


namespace Client.VueModel.Scenarioss
{

    /// <summary>
    /// Représente une vue-modèle pour un scénario, reliant le modèle de scénario et son conteneur d'arbre (TreeContainer).
    /// Fournit des méthodes pour manipuler et visualiser les scénarios sous forme d'arborescences.
    /// </summary>
    public class ScenarioVM : Notificateur
    {

        private Scenario model;
        private TreeContainer treeContainer;


        /// <summary>
        /// Obtient le modèle sous-jacent associé à cette vue-modèle.
        /// </summary>
        public Scenario Model { get { return model; } }


        /// <summary>
        /// Obtient ou définit le conteneur d'arbre associé au scénario.
        /// </summary>
        public TreeContainer TreeContainer
        {
            get { return treeContainer; }
            set { treeContainer = value; }
        }


        /// <summary>
        /// Obtient ou définit l'identifiant du scénario.
        /// </summary>
        public int Id
        {
            get { return model.id; }
            set { model.id = value; }
        }


        /// <summary>
        /// Obtient ou définit le nom du scénario.
        /// </summary>
        public string Nom
        {
            get { return model.nom; }
            set { model.nom = value; }
        }


        /// <summary>
        /// Obtient la question initiale du scénario.
        /// </summary>
        public Question QuestionInitiale
        {
            get { return model.questionInitiale; }
        }


        /// <summary>
        /// Obtient ou définit la date de modification du scénario.
        /// </summary>
        public DateTime? DateModification
        {
            get { return model.dateModification; }
            set { model.dateModification = value; }
        }


        /// <summary>
        /// Obtient le message de la première question du scénario.
        /// </summary>
        public string PremiereQuestion
        {
            get { return model.questionInitiale.message; }
        }


        /// <summary>
        /// Obtient le nombre total de nœuds (questions et transitions) dans l'arbre du scénario.
        /// </summary>
        public int NbNoeuds
        {
            get
            {
                int res = 0;

                if (model.questionInitiale != null)
                {
                    res = CompterNoeuds(model.questionInitiale);
                }

                return res;
            }
        }

        /// <summary>
        /// Compte le nombre de nœuds dans l'arbre de questions à partir d'une question donnée.
        /// </summary>
        /// <param name="question"></param>
        /// <returns></returns>
        private int CompterNoeuds(Question question)
        {
            int nbNoeuds = 1;

            foreach (Question questionEnfant in question.transitions.Values)
            {
                nbNoeuds++;
                if (questionEnfant != null)
                {
                    nbNoeuds += CompterNoeuds(questionEnfant);
                }
            }

            return nbNoeuds;
        }


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ScenarioVM"/> avec un modèle de scénario et un conteneur d'arbre.
        /// </summary>
        /// <param name="model">Scenario model</param>
        /// <param name="treeContainer"></param>
        public ScenarioVM(Scenario model, TreeContainer treeContainer)
        {
            this.model = model;
            this.treeContainer = treeContainer;
        }


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ScenarioVM"/> avec un modèle de scénario.
        /// </summary>
        /// <param name="model">Scenario model</param>
        public ScenarioVM(Scenario model)
        {
            this.model = model;
            treeContainer = new TreeContainer();
        }


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ScenarioVM"/> avec un conteneur d'arbre.
        /// </summary>
        /// <param name="treeContainer">conteneur d'arbre</param>
        public ScenarioVM(TreeContainer treeContainer)
        {
            model = new Scenario();
            this.treeContainer = treeContainer;
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ScenarioVM"/>.
        /// </summary>
        public ScenarioVM()
        {
            model = new Scenario();
            treeContainer = new TreeContainer();
        }


        /// <summary>
        /// Crée les questions du scénario à partir du treeContainer
        /// </summary>
        public void CreerQuestionsScenario()
        {
            TreeContainerManager manager = new TreeContainerManager(treeContainer);
            TreeNode noeudRacine = manager.ObtenirNoeudRacine();

            Question questionInitiale = NoeudVersQuestion(noeudRacine);

            model.questionInitiale = questionInitiale;
        }

        /// <summary>
        /// Permet de convertir une arborescence de TreeNodes en une arborescence de Questions (récursivement)
        /// </summary>
        /// <param name="noeud">neoud racine</param>
        /// <returns>question initiale</returns>
        private Question NoeudVersQuestion(TreeNode noeud)
        {
            Question question = new Question();

            // Récupérer le texte du bouton principal
            question.message = TreeContainerManager.RecupererTexteNoeud(noeud);

            // Parcourir les enfants qui sont des réponses
            foreach (TreeNode reponseNoeud in noeud.TreeChildren)
            {

                
                EtatReponse etatReponse = CouleursEtatReponse.ObtenirEtatSuivantCouleurFond(RecupererCouleurFondNoeud(reponseNoeud));

                string texteReponse = TreeContainerManager.RecupererTexteNoeud(reponseNoeud);


                // Si le noeud n'a pas d'enfants, c'est une transition vers une question nulle (fin du scénario)
                if (reponseNoeud.TreeChildren.Count == 0)
                {                    
                    question.AjouterTransition(new Reponse(texteReponse, etatReponse), null);
                }
                else
                {
                    foreach (TreeNode reponseNoeudEnfant in reponseNoeud.TreeChildren)
                    {
                        question.AjouterTransition(new Reponse(texteReponse, etatReponse), NoeudVersQuestion(reponseNoeudEnfant));
                    }
                }
            }

            return question;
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
        /// Récupère la couleur de fond du noeud
        /// </summary>
        /// <param name="noeud"></param>
        /// <returns></returns>
        /// <exception cref="ExceptionArbre">si le contenu du noeud n'est pas trouvé</exception>
        private SolidColorBrush RecupererCouleurFondNoeud(TreeNode noeud)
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
    }
}
