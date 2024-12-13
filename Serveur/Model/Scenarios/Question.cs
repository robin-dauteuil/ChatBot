using Serveur.Model.Conversations.ExceptionConversation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Serveur.Model.Scenarios
{
    /// <summary>
    /// Représente une question dans un scénario de chatbot, avec ses transitions vers d'autres questions.
    /// </summary>
    public class Question
    {
        private int _id;
        private Dictionary<string, Question> _transitions = new Dictionary<string, Question>();
        private string _message;
        private int _profondeur;

        /// <summary>
        /// Obtient ou définit le message associé à cette question.
        /// </summary>
        public string message
        {
            get => _message;
            set => _message = value;
        }

        /// <summary>
        /// Obtient ou définit les transitions de la question, mappant une réponse à une autre question.
        /// </summary>
        public Dictionary<string, Question> transitions
        {
            get => _transitions;
            set => _transitions = value;
        }

        /// <summary>
        /// Obtient ou définit l'identifiant unique de la question.
        /// </summary>
        public int id
        {
            get => _id;
            set => _id = value;
        }

        /// <summary>
        /// Obtient ou définit la profondeur de la question dans l'arbre de questions.
        /// </summary>
        public int profondeur
        {
            get => _profondeur;
            set => _profondeur = value;
        }

        /// <summary>
        /// Passe à la question suivante en fonction de la réponse donnée.
        /// </summary>
        /// <param name="reponse">La réponse fournie par l'utilisateur.</param>
        /// <returns>La question suivante à afficher.</returns>
        /// <exception cref="ExceptionFinScenario">Lancée si la conversation est terminée ou si la réponse est "STOP".</exception>
        public Question PasserSuivante(string reponse)
        {
            VerifierFinConversation(reponse);

            Question prochaineQuestion = this;

            if (this._transitions.ContainsKey(reponse))
            {
                prochaineQuestion = this._transitions[reponse];
            }
            else if (this._transitions.ContainsKey(Ressources.StringsServeur.TOUTES))
            {
                prochaineQuestion = transitions[Ressources.StringsServeur.TOUTES];
            }

            return prochaineQuestion;
        }

        /// <summary>
        /// Vérifie si la conversation doit se terminer en fonction de la réponse.
        /// </summary>
        /// <param name="reponse">La réponse donnée par l'utilisateur.</param>
        /// <exception cref="ExceptionFinScenario">Lancée si aucune transition n'est disponible ou si la réponse est "STOP".</exception>
        private void VerifierFinConversation(string reponse)
        {
            if (!this._transitions.Any() )
            {
                throw new ExceptionFinScenario();
            }
            else if(reponse == Ressources.StringsServeur.STOP)
            {
                throw new ExceptionReponseStop();
            }
        }

        /// <summary>
        /// Ajoute une transition entre cette question et une autre question, basée sur une réponse donnée.
        /// </summary>
        /// <param name="reponse">La réponse associée à la transition.</param>
        /// <param name="question">La question vers laquelle la transition conduit.</param>
        public void AjouterTransition(string reponse, Question question)
        {
            // Ajouter la réponse en majuscules
            string reponseEnMajuscules = reponse.ToUpper();
            _transitions.Add(reponseEnMajuscules, question);
        }


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Question"/> avec un message donné.
        /// </summary>
        /// <param name="message">Le message associé à la question.</param>
        public Question(string message)
        {
            this.message = message;
            this._transitions = new Dictionary<string, Question>();
        }

        public Question(string message, int id = 0)
        {
            this._id = id;

            this._message = message;
            this._transitions = new Dictionary<string, Question>();
        }



        /// <summary>
        /// Renvoie une chaîne formatée contenant le message de la question
        /// et les possibilités de réponses, ou juste le message s'il n'y a pas de transitions.
        /// </summary>
        /// <returns>Une chaîne formatée avec le message et éventuellement les réponses possibles.</returns>
        public string ObtenirMessageFormateAvecPossibilites()
        {
            // Définir la base du message formaté avec le message de la question
            string messageFormat = message;

            // Ajouter les réponses possibles s'il y a des transitions
            if (_transitions.Any())
            {
                string reponses = string.Join(", ", _transitions.Keys);
                messageFormat += $"\n\nRéponses possibles : {reponses}";
            }

            // Retourner le message formaté
            return messageFormat;
        }

        public Question()
        {
            this.id = 0;
            this._message = "";
            this._transitions = new Dictionary<string, Question>();
        }

    }
}
