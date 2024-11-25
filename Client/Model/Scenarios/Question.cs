using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarios
{
    public class Question
    {
        private Dictionary<string, Question> _transitions;

        private string _message;


        public string message { get => _message; set => _message = value; }
        public Dictionary<string, Question> transitions { get => _transitions; set => _transitions = value; }

        public void AjouterTransition(string reponse, Question question)
        {
            _transitions.Add(reponse, question);
        }


        public Question(string message)
        {
            this._message = message;
            this._transitions = new Dictionary<string, Question>();
        }

        public Question()
        {
            this._message = "";
            this._transitions = new Dictionary<string, Question>();
        }
    }
}
