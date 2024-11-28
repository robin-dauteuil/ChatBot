using ChatBotProj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Scenarios
{
    public class Question
    {

        private int _id;
        private Dictionary<string, Question> _transitions;

        private string _message;


        public string message { get => _message; set => _message = value; }
        public Dictionary<string, Question> transitions { get => _transitions; set => _transitions = value; }
        public int id { get => _id; set => _id = value; }

        public Question PasserSuivante(string reponse)
        {
            VerifierFinConversation(reponse);

            Question prochaineQuestion = this;
            if (this._transitions.ContainsKey(reponse))
            {
                prochaineQuestion = this._transitions[reponse];
            }
            else if(this._transitions.ContainsKey("TOUTES")) prochaineQuestion = transitions["TOUTES"];

            return prochaineQuestion;
        }


        private void VerifierFinConversation(string reponse)
        {
            if (!this._transitions.Any() || reponse == "STOP") throw new ExceptionFinScenario();

        }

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
