using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarios
{
    public class Scenario
    {
        private int _id;
        private string _nom;
        private List<Question> _questions;

        public Scenario()
        {
            this._questions = new List<Question>();


        }

        public List<Question> questions { get => _questions; }
        public string nom { get => _nom; set => _nom = value; }
        public int id { get => _id; set => _id = value; }

        public void AjouterQuestion(Question question)
        {
            _questions.Add(question);
        }


    }
}
