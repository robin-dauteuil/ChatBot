using Client.Model.Scenarioss;
using Client.Vue.Scenarioss.ArbreScenarios.TreeContainer;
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

namespace Client.VueModel.Scenarioss
{
    public class ScenarioVM : Notificateur
    {

        private Scenario model;
        private TreeContainer treeContainer;

        public Scenario Model { get { return model; } }

        public TreeContainer TreeContainer
        {
            get { return treeContainer; }
            set { treeContainer = value; }
        }

        public int Id
        {
            get { return model.id; }
            set { model.id = value; }
        }

        public string Nom
        {
            get { return model.nom; }
            set { model.nom = value; }
        }

        public Question QuestionInitiale
        {
            get { return model.questionInitiale; }
        }

        public DateTime? DateModification
        {
            get { return model.dateModification; }
            set { model.dateModification = value; }
        }

        public string PremiereQuestion
        {
            get { return model.questionInitiale.message; }
        }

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

        public ScenarioVM(Scenario model, TreeContainer treeContainer)
        {
            this.model = model;
            this.treeContainer = treeContainer;
        }

        public ScenarioVM(Scenario model)
        {
            this.model = model;
            treeContainer = new TreeContainer();
        }

        public ScenarioVM(TreeContainer treeContainer)
        {
            model = new Scenario();
            this.treeContainer = treeContainer;
        }

        public ScenarioVM()
        {
            model = new Scenario();
            treeContainer = new TreeContainer();
        }


        /// <summary>
        /// Crée les questions du scénario à partir du treeContainer
        /// </summary>
        /// <exception cref="Exception">se lève si le noeud racine n'est pas trouvé</exception>
        public void CreerQuestionsScenario()
        {
            TreeNode noeudRacine = treeContainer.FindName(treeContainer.Root) as TreeNode;

            if (noeudRacine == null)
            {
                throw new ExceptionArbre("Le noeud racine n'a pas été trouvé");
            }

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
            question.message = RecupererTexteNoeud(noeud);

            // Parcourir les enfants qui sont des réponses
            foreach (TreeNode reponseNoeud in noeud.TreeChildren)
            {
                string texteReponse = RecupererTexteNoeud(reponseNoeud);
                EtatReponse etatReponse = CouleursEtatReponse.ObtenirEtatSuivantCouleurFond(RecupererCouleurFondNoeud(reponseNoeud));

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
