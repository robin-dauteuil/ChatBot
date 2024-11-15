using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBotProj
{
    public class Question
    {

        private Dictionary<ENUM_REPONSES, Question> transitions = new Dictionary<ENUM_REPONSES, Question>();

        private string message;

        public string Message { get; internal set; }
        public Dictionary<ENUM_REPONSES, Question> Transitions { get => transitions; set => transitions = value; }

        public Question PasserSuivante(ENUM_REPONSES reponse)
        {
            Question question = this;
            if (this.transitions.ContainsKey(reponse))
            {
                question = this.transitions[reponse];
            }
            else if (!this.transitions.Any() || reponse == ENUM_REPONSES.STOP) throw new ExceptionFinScenario();

             return question;
        }



        public void AjouterTransition(ENUM_REPONSES reponse, Question question)
        {
            this.transitions.Add(reponse, question);
        }
    }
}
