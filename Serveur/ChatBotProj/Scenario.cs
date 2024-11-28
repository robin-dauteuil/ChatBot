using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Serveur.ChatBotProj
{
    public class Scenario
    {
        private int _id;
        private string _nom;
        private List<Question> _questions;

        

        private Question _questionInitiale;
        private Question _questionActuelle;
        

        public Scenario()
        {
            this._questions = new List<Question>();

           
        }

        public Question questionActuelle { get => _questionActuelle; set => _questionActuelle = value; }
        public Question questionInitiale { get => _questionInitiale; set => _questionInitiale = value; }
        public List<Question> questions { get => _questions; set => _questions = value; }
        public string nom { get => _nom; set => _nom = value; }
        public int id { get => _id; set => _id = value; }

        public Question PasserQuestionSuivante(ENUM_REPONSES reponse)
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
