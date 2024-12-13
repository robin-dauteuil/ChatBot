using Client.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
    /// <summary>
    /// Repr�sente une question dans un sc�nario, avec son message et ses transitions possibles.
    /// </summary>
    public class Question
    {

        private int _id;
   
        private Dictionary<Reponse, Question> _transitions;

        private string _message;

        private int _profondeur;

        /// <summary>
        /// Identifiant unique de la question.
        /// </summary>
        /// exception cref="ArgumentOutOfRangeException">Lev�e si l'identifiant est inf�rieur � 0.</exception>
        public int id 
        { 
            get => _id;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "L'identifiant de la question doit �tre un entier positif.");
                _id = value;
            }
        }

        /// <summary>
        /// Message associ� � la question.
        /// </summary>
        /// exception cref="ArgumentException">Lev�e si le message est vide ou null.</exception>
        public string message
        { 
            get {return new string(_message); }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Le message ne peut pas �tre vide ou null.", nameof(value));
                _message = value;
            }
        }


        /// <summary>
        /// Dictionnaire contenant les transitions possibles, o� la cl� est la r�ponse
        /// et la valeur est la question suivante.
        /// </summary>
        [JsonConverter(typeof(ConvertisseurDictionnaireReponseQuestion))]
        public Dictionary<Reponse, Question> transitions { get => _transitions; set => _transitions = value; }
      
        /// <summary>
        /// Profondeur de la question dans l'arbre de questions.
        /// </summary>
        public int profondeur { get => _profondeur; set => _profondeur = value; }

        /// <summary>
        /// Ajoute une transition vers une autre question en fonction d'une r�ponse donn�e.
        /// </summary>
        /// <param name="reponse">La r�ponse qui d�clenche la transition.</param>
        /// <param name="question">La question vers laquelle la transition conduit.</param>
        /// <exception cref="ArgumentException">Lev�e si une transition avec la m�me r�ponse existe d�j�.</exception>
        public void AjouterTransition(Reponse reponse, Question question)
        {
            _transitions.Add(reponse, question);
        }


        /// <summary>
        /// Constructeur qui initialise une question avec un message et un identifiant.
        /// </summary>
        /// <param name="message">Le message de la question.</param>
        /// <param name="id">L'identifiant unique de la question. Par d�faut, 0.</param>
        public Question(string message, int id = 0)
        {
            this._id = id;
            this._message = message;
            this._transitions = new Dictionary<Reponse, Question>();
        }

        /// <summary>
        /// Constructeur par d�faut qui initialise une question vide.
        /// </summary>
        public Question()
        {
            this.id = 0;
            this._message = "";
            this._transitions = new Dictionary<Reponse, Question>();
        }
    }
}
