using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.Model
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
        public List<Question> Questions { get => questions;  }

        public void AjouterQuestion(Question question)
        {
            questions.Add(question);
        }


    }
}
