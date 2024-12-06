using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
    /// <summary>
    /// Représente une question dans un scénario, avec son message et ses transitions possibles.
    /// </summary>
    public class Question
    {

        private int _id;
   
        private Dictionary<string, Question> _transitions;

        private string _message;

        private int _profondeur;

        /// <summary>
        /// Identifiant unique de la question.
        /// </summary>
        public int id { get => _id; set => _id = value; }

        /// <summary>
        /// Message associé à la question.
        /// </summary>
        public string message { get => _message; set => _message = value; }

        /// <summary>
        /// Dictionnaire contenant les transitions possibles, où la clé est la réponse
        /// et la valeur est la question suivante.
        /// </summary>
        public Dictionary<string, Question> transitions { get => _transitions; set => _transitions = value; }

        /// <summary>
        /// Profondeur de la question dans l'arbre de questions.
        /// </summary>
        public int profondeur { get => _profondeur; set => _profondeur = value; }


        /// <summary>
        /// Ajoute une transition vers une autre question en fonction d'une réponse donnée.
        /// </summary>
        /// <param name="reponse">La réponse qui déclenche la transition.</param>
        /// <param name="question">La question vers laquelle la transition conduit.</param>
        /// <exception cref="ArgumentException">Levée si une transition avec la même réponse existe déjà.</exception>
        public void AjouterTransition(string reponse, Question question)
        {
            _transitions.Add(reponse, question);
        }


        /// <summary>
        /// Constructeur qui initialise une question avec un message et un identifiant.
        /// </summary>
        /// <param name="message">Le message de la question.</param>
        /// <param name="id">L'identifiant unique de la question. Par défaut, 0.</param>
        public Question(string message, int id = 0)
        {
            this._id = id;
            this._message = message;
            this._transitions = new Dictionary<string, Question>();
        }

        /// <summary>
        /// Constructeur par défaut qui initialise une question vide.
        /// </summary>
        public Question()
        {
            this.id = 0;
            this._message = "";
            this._transitions = new Dictionary<string, Question>();
        }
    }
}
