using Client.Model.Scenarioss;

namespace Client.VueModel.Scenarioss
{
    public class QuestionVM : Notificateur
    {
        private Question model;
        private readonly Dictionary<string, QuestionVM> transitions;

        public Dictionary<string, QuestionVM> Transitions => transitions;

        public int Id => model.id;
        public string Message => model.message;
        public int Profondeur => model.profondeur;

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
