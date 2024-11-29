using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
    public class Question
    {

        private int _id;
   
        private Dictionary<string, Question> _transitions;

        private string _message;

        public int id { get => _id; set => _id = value; }
        public string message { get => _message; set => _message = value; }
        public Dictionary<string, Question> transitions { get => _transitions; set => _transitions = value; }
        public int id { get => _id; set => _id = value; }

        

        public Question PasserSuivante(string reponse)
        {
            Question question = this;
            if (this._transitions.ContainsKey(reponse))
            {
                question = this._transitions[reponse];
            }
            else if (!this._transitions.Any() || reponse == "STOP") throw new Exception();

            return question;
        }

        public void AjouterTransition(string reponse, Question question)
        {
            _transitions.Add(reponse, question);
        }

        public Question(string message, int id = 0)
        {
            this._id = id;
            this._message = message;
            this._transitions = new Dictionary<string, Question>();
        }

        public Question()
        {
            this.id = 0;
            this._message = "";
            this._transitions = new Dictionary<string, Question>();
        }
    }
}
