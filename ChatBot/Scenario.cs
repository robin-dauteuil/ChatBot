using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot
{
    internal class Scenario
    {

        private List<Question> questions;

        private Question questionActuelle;

        private Question questionInitiale;

        

        public Scenario()
        {
            this.questions = new List<Question>();
        }


        public Question PasserQuestionSuivante(ENUM_REPONSES reponse)
        {
            this.questionActuelle = this.questionActuelle.PasserSuivante(reponse);
            return this.questionActuelle;
        }
    }
}
