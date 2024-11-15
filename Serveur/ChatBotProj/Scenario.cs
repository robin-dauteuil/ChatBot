using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBotProj
{
    public class Scenario
    {

        private List<Question> questions;

        

        private Question questionInitiale;
        private Question questionActuelle;
        

        public Scenario()
        {
            this.questions = new List<Question>();

           
        }

        public Question QuestionActuelle { get => questionActuelle; set => questionActuelle = value; }
        public Question QuestionInitiale { get => questionInitiale; set => questionInitiale = value; }
        public List<Question> Questions { get => questions; set => questions = value; }
        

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
