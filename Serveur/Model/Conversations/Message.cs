using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Conversations
{
    /// <summary>
    /// Représente un message dans le contexte des conversations avec les prospects.
    /// </summary>
    /// <remarks>
    /// Cette classe est utilisée pour stocker les informations liées à un message, 
    /// qu'il s'agisse d'un message envoyé par le chatbot ou d'un message reçu d'un prospect.
    /// </remarks>

    public class Message
    {

        private int _id;
        private string _contenu;
        private DateTime _date;
        private bool _envoyeParProspect;
        private bool _estImage;

        /// <summary>
        /// id du message
        /// </summary>
        public int id
        {
            get
            {
                return _id;
            }
            set
            {
                _id = value;
            }
        }



        /// <summary>
        /// Contenu du message
        /// </summary>
        public string contenu
        {
            get
            {
                return _contenu;
            }
            set
            {
                _contenu = value;
            }
        }

        /// <summary>
        /// Date du message
        /// </summary>
        public DateTime date
        {
            get
            {
                return _date;
            }

            set
            {
                _date = value;
            }
        }

        /// <summary>
        /// Vrai si le message a été envoyé par le prospect
        /// </summary>
        public bool envoyeParProspect
        {
            get
            {
                return _envoyeParProspect;
            }

            set
            {
                _envoyeParProspect = value;
            }
        }

        /// <summary>
        /// Vrai si le message est une image
        /// </summary>
        public bool estImage
        {
            get
            {
                return _estImage;
            }

            set
            {
                _estImage = value;
            }
        }

        //public string adresseExpediteur { get => _adresseExpediteur; set => _adresseExpediteur = value; }

        /// <summary>
        /// Constructeur
        /// </summary>
        /// <param name="id"></param>
        /// <param name="contenu"></param>
        /// <param name="date"></param>
        /// <param name="envoyeParProspect"></param>
        /// <param name="estImage"></param>
        public Message(int id, string contenu, DateTime date, bool envoyeParProspect, bool estImage = false)
        {
            this._id = id;
            this._contenu = contenu;
            this._date = date;
            this._envoyeParProspect = envoyeParProspect;
            this._estImage = estImage;
        }

        /// <summary>
        /// Constructeur vide
        /// </summary>
        public Message()
        {
        }

    }
}
