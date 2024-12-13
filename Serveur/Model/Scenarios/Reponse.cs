using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Scenarios
{
    /// <summary>
    /// Représente une réponse à une question dans un scénario de chatbot.
    /// </summary>
    public class Reponse : IEquatable<Reponse>
    {
        private string _message;
        private EtatReponse _etat;

        /// <summary>
        /// Message de la réponse
        /// </summary>
        public string message
        {
            get => _message;
            set => _message = value;
        }

        /// <summary>
        /// Etat de la réponse
        /// </summary>
        public EtatReponse etat
        {
            get => _etat;
            set => _etat = value;
        }

        /// <summary>
        /// Constructeur par initialisation
        /// </summary>
        /// <param name="message"></param>
        /// <param name="etat"></param>
        public Reponse(string message, EtatReponse etat)
        {
            this._message = message;
            this._etat = etat;
        }

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Reponse()
        {
            this._message = "";
            this._etat = EtatReponse.NEUTRE;
        }

        public override string ToString()
        {
            return $"{_etat}:{_message}";
        }

        public bool Equals(Reponse other)
        {
            return other != null && _message == other._message && _etat == other._etat;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_message, _etat);
        }
    }
}
