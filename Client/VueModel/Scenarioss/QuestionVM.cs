using Client.Model.Scenarioss;

namespace Client.VueModel.Scenarioss
{

    /// <summary>
    /// VueModèle d'une question
    /// </summary>
    public class QuestionVM 
    {
        private Question model;
        private readonly Dictionary<Reponse, QuestionVM> transitions;


        public Dictionary<Reponse, QuestionVM> Transitions => transitions;


        /// <summary>
        /// Transitions possibles
        /// </summary>
        public Dictionary<string, QuestionVM> Transitions
        {
            get { return new Dictionary<string, QuestionVM>(transitions);}
            
        }

        public string Message 
        { 
            get { return new string(model.message); }
        }


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="QuestionVM"/>
        /// </summary>
        /// <param name="model">Question model</param>
        public QuestionVM(Question model)
        {
            this.model = model;
            this.transitions = new Dictionary<Reponse, QuestionVM>();
            foreach (var transition in model.transitions)
            {
                transitions.Add(transition.Key, new QuestionVM(transition.Value));
            }
        }
    }
}
