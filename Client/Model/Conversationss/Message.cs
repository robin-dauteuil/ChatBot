namespace Client.Model.Conversationss
{

    /// <summary>
    /// Représente un message dans une conversation.
    /// </summary>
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
                if(!string.IsNullOrEmpty(value))
                {
                    _contenu = value;
                }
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

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Message"/> avec des paramètres spécifiés.
        /// </summary>
        /// <param name="id">Identifiant unique du message.</param>
        /// <param name="contenu">Contenu texte du message.</param>
        /// <param name="date">Date et heure d'envoi du message.</param>
        /// <param name="envoyeParProspect">Indique si le message a été envoyé par le prospect.</param>
        /// <param name="estImage">Indique si le message contient une image (facultatif).</param>
        public Message(int id, string contenu, DateTime date, bool envoyeParProspect, bool estImage = false)
        {
            this._id = id;
            this._contenu = contenu;
            this._date = date;
            this._envoyeParProspect = envoyeParProspect;
            this._estImage = estImage;
        }

       
    }
}
