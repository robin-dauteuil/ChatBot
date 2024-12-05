using Client.Model.Campagness;
using Client.Model.Prospectss;
using Client.Model.Scenarioss;
using System;
using System.Collections.Generic;

using System.ComponentModel;

namespace Client.Model.Conversationss
{
    public class Conversation : INotifyPropertyChanged
    {
        private int _id;
        private EtatConversation _etat;
        private List<Message> _messages;
        private Question _questionActuelle;
        private Campagne _campagne;
        private int _idProspect;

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
        /// Campagne de la conversation
        /// </summary>
        public Campagne campagne
        {
            get
            {
                return _campagne;
            }

            set
            {
                _campagne = value;
            }
        }

        /// <summary>
        /// Prospect de la conversation
        /// </summary>
        public int idProspect
        {
            get
            {
                return _idProspect;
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
