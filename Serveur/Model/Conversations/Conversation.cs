
﻿using Serveur.Model.Campagnes;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Serveur.Model.Conversations
{
    public class Conversation
    {
        private int _id;
        private EtatConversation _etat;
        private List<Message> _messages;

        private Prospect _prospect;
       


        public event PropertyChangedEventHandler? PropertyChanged;

        private Question _questionActuelle;
        private Campagne _campagne;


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
        /// Constructeur
        /// </summary>
        /// <param name="id"></param>
        /// <param name="etat"></param>
        /// <param name="messages"></param>
        /// <param name="prospect"></param>
        /// <param name="questionActuelle"></param>
        public Conversation(int id, EtatConversation etat, List<Message> messages, Prospect prospect, Question questionActuelle)
        {
            _id = id;
            _etat = etat;
            _messages = messages;
            _prospect = prospect;
            _questionActuelle = questionActuelle;
        }




        public Conversation()
        {
        }



    }
}
