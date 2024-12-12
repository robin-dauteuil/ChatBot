using Client.Vue.Scenarioss.Ressources.TreeContainer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Vue.Scenarioss.Ressources
{
    /// <summary>
    /// Classe permettant de vérifier la validité d'un scénario
    /// </summary>
    public static class ScenarioValidateur
    {
        /// <summary>
        /// Vérifie si le scénario est valide
        /// </summary>
        /// <param name="manager">manager de l'arbre</param>
        /// <param name="nomScenario">nom du scénario</param>
        /// <returns>Vide si valide, sinon contient le message d'erreur</returns>
        public static string VerifierScenario(TreeContainerManager manager, string nomScenario)
        {
            string res = "";

            string nomScenarioValide = VerifierNomScenario(nomScenario);
            string questionsValides = VerifierQuestions(manager);
            string reponsesValides = VerifierReponses(manager);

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
        /// <returns>Vide si valide, sinon contient le message d'erreur</returns>
        private static string VerifierNomScenario(string nomScenario)
        {
            string res = "";

            if (string.IsNullOrWhiteSpace(nomScenario))
            {
                res = "Le nom du scénario ne peut pas être vide.";
            }

            return res;
        }

        /// <summary>
        /// Vérifie si les questions sont valides
        /// </summary>
        /// <returns>Vide si valide, sinon contient le message d'erreur</returns>
        private static string VerifierQuestions(TreeContainerManager manager)
        {
            string res = "";

            if (!VerifierQuestionsPasVides(manager.ObtenirNoeudRacine()))
            {
                res = "Les questions ne peuvent pas être vides.";
            }

            return res;
        }

        /// <summary>
        /// Vérifie si aucune question n'est vide
        /// </summary>
        /// <returns>vrai si aucune question n'est vide</returns>
        private static bool VerifierQuestionsPasVides(TreeNode question)
        {
            bool res = true;

            if (TreeContainerManager.RecupererTexteNoeud(question) == "- Question -") res = false;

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
        /// <returns>Vide si valide, sinon contient le message d'erreur</returns>
        private static string VerifierReponses(TreeContainerManager manager)
        {
            string res = "";

            if (!VerifierReponsesPasIdentiques(manager.ObtenirNoeudRacine()))
            {
                res = "Une question ne peut pas avoir 2 réponses identiques.";
            }

            return res;
        }

        /// <summary>
        /// Vérifie que 2 réponses à une question ne sont pas identiques
        /// </summary>
        /// <param name="question"></param>
        /// <returns>vrai si aucune question n'a de réponses identiques</returns>
        private static bool VerifierReponsesPasIdentiques(TreeNode question)
        {
            bool res = true;
            List<string> reponses = new List<string>();

            foreach (var noeudReponse in question.TreeChildren)
            {
                string texteReponse = TreeContainerManager.RecupererTexteNoeud((TreeNode)noeudReponse);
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
    }
}
