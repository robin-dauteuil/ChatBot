using Client.Model.Campagness;
using Client.Model.Prospectss;
using Client.Model.Scenarioss;
using System;
using System.Collections.Generic;

using System.ComponentModel;

namespace Client.Model.Conversationss
{
    /// <summary>
    /// Représente une conversation dans le cadre d'une campagne ou d'un scénario.
    /// Une conversation est associée à un prospect et contient des messages échangés ainsi que son état actuel.
    /// </summary>
    public class Conversation : INotifyPropertyChanged
    {
        private int _id;
        private EtatConversation _etat;
        private List<Message> _messages;
        private Question _questionActuelle;
        private Campagne _campagne;
        private int _idProspect;


        /// <summary>
        /// Événement déclenché lorsqu'une propriété de la conversation change.
        /// Implémente l'interface <see cref="INotifyPropertyChanged"/>.
        /// </summary>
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
        /// Initialise une nouvelle instance de la classe <see cref="Conversation"/>.
        /// </summary>
        /// <param name="id">Identifiant unique de la conversation.</param>
        /// <param name="etat">État initial de la conversation.</param>
        /// <param name="messages">Liste des messages échangés.</param>
        /// <param name="questionActuelle">Question actuelle dans le scénario.</param>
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
