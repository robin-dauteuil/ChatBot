using Serveur.Model.Campagnes;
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

    /// <summary>
    /// Représente une conversation entre un prospect et le chatbot.
    /// </summary>
    /// <remarks>
    /// La classe contient des informations sur l'état de la conversation, 
    /// les messages échangés, la question actuelle, et la campagne associée.
    /// </remarks>
    public class Conversation
    {
        private int _id;
        private EtatConversation _etat;
        private List<Message> _messages;


        private Prospect _prospect;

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
        /// Obtient ou définit la campagne associée à cette conversation.
        /// </summary>
        public Campagne campagne { get => _campagne; set => _campagne = value; }

        /// <summary>
        /// Obtient ou définit la question actuelle de la conversation.
        /// </summary>
        /// <remarks>
        /// La question actuelle représente la dernière question posée par le chatbot ou à laquelle le prospect doit répondre.
        /// </remarks>
        public Question questionActuelle { get => _questionActuelle; set => _questionActuelle = value; }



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
