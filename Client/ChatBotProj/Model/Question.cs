using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.Model
{
    public class Question
    {
        private Dictionary<ENUM_REPONSES, Question> _transitions = new Dictionary<ENUM_REPONSES, Question>();

        private string _message = "";

        
        public string message { get => _message; set => _message = value; }
        public Dictionary<ENUM_REPONSES, Question> transitions { get => _transitions; set => _transitions = value; }

       



        public void AjouterTransition(ENUM_REPONSES reponse, Question question)
        {
            _transitions.Add(reponse, question);
        }

        public Question(string message)
        {
            this._message = message;
            
        }

        public Question()
        {
            this._message = "";
            
        }
    }
}
