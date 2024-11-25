using Client.Model.Scenarios;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Conversations
{
    public class Conversation : INotifyPropertyChanged
    {
        private int _id;
        private EtatConversation _etat;
        private List<Message> _messages;
        private Prospect _prospect;
        private Question _questionActuelle;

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

        /// <summary>
        /// Prospect de la conversation
        /// </summary>
        public Prospect prospect
        {
            get
            {
                return _prospect;
            }

            set
            {
                _prospect = value;
            }
        }

        /// <summary>
        /// Question actuelle de la conversation dans le scénario
        /// </summary>
        public Question questionActuelle
        {
            get
            {
                return _questionActuelle;
            }

            set
            {
                _questionActuelle = value;
            }
        }

        /// <summary>
        /// Constructeur
        /// </summary>
        /// <param name="id"></param>
        /// <param name="etat"></param>
        /// <param name="messages"></param>
        /// <param name="prospect"></param>
        /// <param name="questionActuelle"></param>
        public Conversation(int id, EtatConversation etat, List<Message> messages, Prospect prospect, Question questionActuelle)
        {
            this._id = id;
            this._etat = etat;
            this._messages = messages;
            this._prospect = prospect;
            this._questionActuelle = questionActuelle;
        }
    }
}
