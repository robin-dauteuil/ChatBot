using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Scenarios
{
    public class Scenario
    {
        private int _id;
        private string _nom;
        private Question _questionInitiale;

        public Scenario(int id, string nom, Question questionInitiale)
        {
            this._id = id;
            this._nom = nom;
            this._questionInitiale = questionInitiale;
        }

        public Scenario()
        {

        }

        public Question questionInitiale { get => _questionInitiale; set => _questionInitiale = value; }
        public string nom { get => _nom; set => _nom = value; }
        public int id { get => _id; set => _id = value; }


        public Question PasserQuestionSuivante(string reponse)
        {
            return this._questionInitiale.PasserSuivante(reponse);
        }
    }
}
