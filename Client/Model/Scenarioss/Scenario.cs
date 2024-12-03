using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
    public class Scenario
    {
        private int _id;
        private string _nom;
        private Question _questionInitiale;
        private DateTime? _dateModification;

        public Question questionInitiale
        {
            get => _questionInitiale;
            set { _questionInitiale = value; }
        }
        public string nom { get => _nom; set => _nom = value; }
        public int id { get => _id; set => _id = value; }
        public DateTime? dateModification { get => _dateModification; set => _dateModification = value; }

        public Scenario(int id, string nom, Question questionInitiale, DateTime dateModification)
        {
            this._id = id;
            this._nom = nom;
            this._questionInitiale = questionInitiale;
            this.dateModification = dateModification;
        }

        public Scenario()
        {
            this._id = 0;
        }
           

    }
}
