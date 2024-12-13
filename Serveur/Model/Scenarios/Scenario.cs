using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Scenarios
{
    /// <summary>
    /// Représente un scénario utilisé dans un chatbot. 
    /// Un scénario contient un identifiant, un nom et une question initiale.
    /// </summary>
    public class Scenario
    {
        private int _id;
        private string _nom;
        private Question _questionInitiale;
        private DateTime? _dateModification;


        /// <summary>
        /// La question initiale du scénario.
        /// </summary>
        public Question questionInitiale
        {
            get => _questionInitiale;
            set { _questionInitiale = value; }
        }

        /// <summary>
        /// Le nom du scénario.
        /// </summary>
        public string nom { get => _nom; set => _nom = value; }

        /// <summary>
        /// L'identifiant unique du scénario.
        /// </summary>
        public int id { get => _id; set => _id = value; }


        /// <summary>
        /// La date de la dernière modification du scénario.
        /// </summary>
        public DateTime? dateModification { get => _dateModification; set => _dateModification = value; }


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Scenario"/> avec les valeurs spécifiées.
        /// </summary>
        /// <param name="id">L'identifiant unique du scénario.</param>
        /// <param name="nom">Le nom du scénario.</param>
        /// <param name="questionInitiale">La question initiale du scénario.</param>
        /// <param name="dateModification">La date de la dernière modification du scénario.</param>
        public Scenario(int id, string nom, Question questionInitiale, DateTime dateModification)
        {
            this._id = id;
            this._nom = nom;
            this._questionInitiale = questionInitiale;
            this.dateModification = dateModification;
        }

        /// <summary>
        /// Passe à la question suivante en fonction de la réponse donnée.
        /// </summary>
        /// <param name="reponse">La réponse fournie pour déterminer la prochaine question.</param>
        /// <returns>La question suivante dans le scénario.</returns>
        public Question PasserQuestionSuivante(string reponse)
        {
            return this._questionInitiale.PasserSuivante(reponse);
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Scenario"/>.
        /// </summary>
        /// <exemple>new Scenario { id = idScenario, nom = nom, dateModification = dateModification }</exemple>
        public Scenario()
        {
        }
    }
}
