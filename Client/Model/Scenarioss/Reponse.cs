using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
    public class Reponse
    {
        private string _message;
        private EtatReponse _etat;

        /// <summary>
        /// Message de la réponse
        /// </summary>
        public string Message
        {
            get => _message;
            set => _message = value;
        }

        /// <summary>
        /// Etat de la réponse
        /// </summary>
        public EtatReponse Etat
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
    }
}
