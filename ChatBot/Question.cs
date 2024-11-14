using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot
{
    internal class Question
    {

        private Dictionary<ENUM_REPONSES, Question> transitions;

        private string message;


        public Question PasserSuivante(ENUM_REPONSES reponse)
        {
            Question question = this;
            if (this.transitions.ContainsKey(reponse))
            {
                question = this.transitions[reponse];
            }

            return question;
        }



        public void AjouterTransition(ENUM_REPONSES reponse, Question question)
        {
            this.transitions.Add(reponse, question);
        }
    }
}
