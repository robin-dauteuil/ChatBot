using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    public class QuestionChatbot
    {
        private int _id;
        private Dictionary<ENUM_REPONSES, QuestionChatbot> _transitions = new Dictionary<ENUM_REPONSES, QuestionChatbot>();

        private string _message = "";

        
        public Dictionary<ENUM_REPONSES, QuestionChatbot> Transitions { get => _transitions; set => _transitions = value; }
        public string message { get => _message; set => _message = value; }
        public int id { get => _id; set => _id = value; }

        public QuestionChatbot PasserSuivante(ENUM_REPONSES reponse)
        {
            QuestionChatbot question = this;
            if (this._transitions.ContainsKey(reponse))
            {
                question = this._transitions[reponse];
            }
            else if (!this._transitions.Any() || reponse == ENUM_REPONSES.STOP) throw new ExceptionFinScenario();

             return question;
        }



        public void AjouterTransition(ENUM_REPONSES reponse, QuestionChatbot question)
        {
            this._transitions.Add(reponse, question);
        }
    }
}
