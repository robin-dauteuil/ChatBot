using Client.Model.Scenarioss;

namespace Client.VueModel.Scenarioss
{
    public class QuestionVM : Notificateur
    {
        private Question model;
        private readonly Dictionary<Reponse, QuestionVM> transitions;

        public Dictionary<Reponse, QuestionVM> Transitions => transitions;

        public string Message => model.message;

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
