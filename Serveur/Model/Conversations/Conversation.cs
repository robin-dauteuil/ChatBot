using Serveur.Model.Campagnes;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System.ComponentModel;

namespace Serveur.Model.Conversations
{

    /// <summary>
    /// Represente une conversation entre un prospect et le chatbot.
    /// </summary>
    /// <remarks>
    /// La classe contient des informations sur l'�tat de la conversation, 
    /// les messages �chang�s, la question actuelle, et la campagne associ�e.
    /// </remarks>
    public class Conversation 
    {
        private int _id;
        private EtatConversation _etat;
        private List<Message> _messages;
        private Prospect _prospect;
        private int _idProspect;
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
        /// Obtient ou d�finit la campagne associ�e � cette conversation.
        /// </summary>
        public Campagne campagne { get => _campagne; set => _campagne = value; }

        /// <summary>
        /// Obtient ou d�finit la question actuelle de la conversation.
        /// </summary>
        /// <remarks>
        /// La question actuelle repr�sente la derni�re question pos�e par le chatbot ou � laquelle le prospect doit r�pondre.
        /// </remarks>
        public Question questionActuelle { get => _questionActuelle; set => _questionActuelle = value; }

        /// <summary>
        /// id du prospect auquel la conversation est associee
        /// </summary>
        public int idProspect { get => _idProspect; set => _idProspect = value; }



        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Conversation"/>.
        /// </summary>
        /// <param name="id">L'identifiant unique de la conversation.</param>
        /// <param name="etat">L'état actuel de la conversation, représenté par un objet <see cref="EtatConversation"/>.</param>
        /// <param name="messages">La liste des messages échangés dans la conversation, représentée par une collection de <see cref="Message"/>.</param>
        /// <param name="questionActuelle">La question actuelle posée dans la conversation, représentée par un objet <see cref="Question"/>.</param>
        public Conversation(int id, EtatConversation etat, List<Message> messages, Question questionActuelle)
        {
            this._id = id;
            this._etat = etat;
            this._messages = messages;
            this._questionActuelle = questionActuelle;
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Conversation"/>.
        /// </summary>
        /// <example>
        /// conversation = new Conversation
        /// {
        ///     id = reader.GetInt32(reader.GetOrdinal("ConversationId"))
        /// };
        public Conversation()
        {
        }

    }
}
