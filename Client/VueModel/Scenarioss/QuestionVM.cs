using Client.Model.Scenarioss;

namespace Client.VueModel.Scenarioss
{

    /// <summary>
    /// VueModèle d'une question
    /// </summary>
    public class QuestionVM 
    {
        private Question model;
        private readonly Dictionary<string, QuestionVM> transitions;

        /// <summary>
        /// Transitions possibles
        /// </summary>
        public Dictionary<string, QuestionVM> Transitions => transitions;

        /// <summary>
        /// Id de la question
        /// </summary>
        public int Id => model.id;

        /// <summary>
        /// Message de la question
        /// </summary>
        public string Message => model.message;

        /// <summary>
        /// Profondeur de la question dans le scénario
        /// </summary>
        public int Profondeur => model.profondeur;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="QuestionVM"/>
        /// </summary>
        /// <param name="model">Question model</param>
        public QuestionVM(Question model)
        {
            this.model = model;
            this.transitions = new Dictionary<string, QuestionVM>();
            foreach (var transition in model.transitions)
            {
                transitions.Add(transition.Key, new QuestionVM(transition.Value));
            }
        }
    }
}
