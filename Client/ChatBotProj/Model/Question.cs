using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.Model
{
    public class Question
    {
        private Dictionary<string, Question> _transitions = new Dictionary<string, Question>();

        private string _message = "";

        private int _id;

        public int id { get => _id; set => _id = value; }
        public string message { get => _message; set => _message = value; }
        public Dictionary<string, Question> transitions { get => _transitions; set => _transitions = value; }

       



        public void AjouterTransition(string reponse, Question question)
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
