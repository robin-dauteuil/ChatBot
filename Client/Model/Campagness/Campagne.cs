
using Client.Model.Scenarioss;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Campagness
{

    /// <summary>
    /// Représente une campagne de démarchage, incluant son identifiant, son nom et sa date de début.
    /// </summary>
    public class Campagne
    {
        private int _id;
        private string _nom;
        private DateTime _dateDebut;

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
                if(!string.IsNullOrEmpty(value))
                {
                    _nom = value;
                }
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

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Campagne"/> avec les valeurs spécifiées.
        /// </summary>
        /// <param name="id">Identifiant unique de la campagne.</param>
        /// <param name="nom">Nom de la campagne.</param>
        /// <param name="dateDebut">Date de début de la campagne.</param>
        public Campagne(int id, string nom, DateTime dateDebut)
        {
            _id = id;
            _nom = nom;
            _dateDebut = dateDebut;
        }

       
    }
}
