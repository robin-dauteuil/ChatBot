using System;

namespace Client.Model.Scenarioss
{
    /// <summary>
    /// Représente un scénario utilisé dans un chatbot, contenant une question initiale.
    /// </summary>
    public class Scenario
    {
        private int _id;
        private string _nom;
        private Question _questionInitiale;
        private DateTime? _dateModification;

        /// <summary>
        /// Obtient ou définit la question initiale du scénario.
        /// </summary>
        public Question questionInitiale
        {
            get => _questionInitiale;
            set => _questionInitiale = value;
        }

        /// <summary>
        /// Obtient ou définit le nom du scénario.
        /// </summary>
        public string nom
        {
            get => _nom;
            set => _nom = value;
        }

        /// <summary>
        /// Obtient ou définit l'identifiant unique du scénario.
        /// </summary>
        public int id
        {
            get => _id;
            set => _id = value;
        }
        /// <summary>
        /// Obtient ou définit la date de modification du scénario.
        /// </summary>
        public DateTime? dateModification { get => _dateModification; set => _dateModification = value; }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Scenario"/> avec les valeurs spécifiées.
        /// </summary>
        /// <param name="id">L'identifiant unique du scénario.</param>
        /// <param name="nom">Le nom du scénario.</param>
        /// <param name="questionInitiale">La question initiale du scénario.</param>
        /// <param name="dateModification">La date de modification du scénario.</param>
        public Scenario(int id, string nom, Question questionInitiale, DateTime dateModification)
        {
            this._id = id;
            this._nom = nom;
            this._questionInitiale = questionInitiale;
            this.dateModification = dateModification;
        }

        /// <summary>
        /// Initialise une nouvelle instance vide de la classe <see cref="Scenario"/>.
        /// </summary>
        public Scenario()
        {
            this._id = 0;
            this._nom = string.Empty;
            this._questionInitiale = new Question();
        }
    }
}
