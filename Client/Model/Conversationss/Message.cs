namespace Client.Model.Conversationss
{
    /// <summary>
    /// Classe métier des messages d'une conversation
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

        /// <summary>
        /// Constructeurpour les messages
        /// </summary>
        /// <param name="id">paramètre de l'id du message</param>
        /// <param name="contenu">le contenu du message</param>
        /// <param name="date">la date à laquelle il a été envoyé</param>
        /// <param name="envoyeParProspect">de quel prospect il provient</param>
        /// <param name="estImage">si ce message est une image ou non</param>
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
