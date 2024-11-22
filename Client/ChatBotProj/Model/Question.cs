using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.Model
{
    public class Question
    {
        private Dictionary<ENUM_REPONSES, Question> transitions = new Dictionary<ENUM_REPONSES, Question>();

        private string message;

        public string Message { get; internal set; }
        public Dictionary<ENUM_REPONSES, Question> Transitions { get => transitions; set => transitions = value; }

       



        public void AjouterTransition(ENUM_REPONSES reponse, Question question)
        {
            transitions.Add(reponse, question);
        }
    }
}
