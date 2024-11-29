using Client.Model.Scenarioss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Campagness
{
    public class Campagne
    {
        private int _id;
        private string _nom;
        private DateTime _dateDebut;
        private Scenario _scenario;

        /// <summary>
        /// id de la campagne
        /// </summary>
        public int id
        {
            get
            {
                return _id;
            }
        }

        /// <summary>
        /// Nom de la campagne
        /// </summary>
        public string nom
        {
            get
            {
                return _nom;
            }

            set
            {
                _nom = value;
            }
        }

        /// <summary>
        /// Date de début de la campagne
        /// </summary>
        public DateTime dateDebut
        {
            get
            {
                return _dateDebut;
            }

            set
            {
                _dateDebut = value;
            }
        }



        public Scenario scenario { get => _scenario; set => _scenario = value; }

        /// <summary>
        /// Constructeur
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nom"></param>
        /// <param name="dateDebut"></param>
        public Campagne(int id, string nom, DateTime dateDebut)
        {
            _id = id;
            _nom = nom;
            _dateDebut = dateDebut;
        }

        public Campagne(int id, string nom)
        {
            this._id = id;
            this._nom = nom;
        }
    }
}
