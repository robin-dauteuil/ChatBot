using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    public class ScenarioChatbot
    {
        private int _id;
        private string _nom;
        private List<QuestionChatbot> _questions;

        

        private QuestionChatbot _questionInitiale;
        private QuestionChatbot _questionActuelle;
        

        public ScenarioChatbot()
        {
            this._questions = new List<QuestionChatbot>();

           
        }

        public QuestionChatbot questionActuelle { get => _questionActuelle; set => _questionActuelle = value; }
        public QuestionChatbot questionInitiale { get => _questionInitiale; set => _questionInitiale = value; }
        public List<QuestionChatbot> questions { get => _questions; set => _questions = value; }
        public string nom { get => _nom; set => _nom = value; }
        public int id { get => _id; set => _id = value; }

        public QuestionChatbot PasserQuestionSuivante(ENUM_REPONSES reponse)
        {
            if (this.questionActuelle == null)
            {
                this.questionActuelle = this.questionInitiale;
            }
            this.questionActuelle = this.questionActuelle.PasserSuivante(reponse);
            return this.questionActuelle;
        }
    }
}
