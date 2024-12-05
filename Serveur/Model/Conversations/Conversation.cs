using Serveur.Model.Campagnes;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System.ComponentModel;

namespace Serveur.Model.Conversations
{
    public class Conversation : INotifyPropertyChanged
    {
        private int _id;
        private EtatConversation _etat;
        private List<Message> _messages;


        private int _idProspect;
        private Question _questionActuelle;
        private Campagne _campagne;

        public event PropertyChangedEventHandler? PropertyChanged;


        /// <summary>
        /// id de la conversation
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
        /// Etat de la conversation
        /// </summary>
        public EtatConversation etat
        {
            get
            {
                return _etat;
            }

            set
            {
                _etat = value;
            }
        }

        /// <summary>
        /// Liste des messages de la conversation
        /// </summary>
        public List<Message> messages
        {
            get
            {
                return _messages;
            }

            set
            {
                _messages = value;
            }
        }

        public Campagne campagne { get => _campagne; set => _campagne = value; }
        public Question questionActuelle { get => _questionActuelle; set => _questionActuelle = value; }

        public int idProspect { get => _idProspect; set => _idProspect = value; }



        /// <summary>
        /// Constructeur
        /// </summary>
        /// <param name="id"></param>
        /// <param name="etat"></param>
        /// <param name="messages"></param>
        /// <param name="prospect"></param>
        /// <param name="questionActuelle"></param>
        public Conversation(int id, EtatConversation etat, List<Message> messages, Question questionActuelle)
        {
            this._id = id;
            this._etat = etat;
            this._messages = messages;
            this._questionActuelle = questionActuelle;
        }

        public Conversation()
        {
        }

    }
}
