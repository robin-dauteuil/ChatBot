using Client.VueModel;
using System.Collections.Generic;

namespace Client.Model.Conversationss
{
    /// <summary>
    /// Classe qui représente un ensemble de conversations.
    /// Elle permet de gérer la liste des conversations associées à une entité.
    /// </summary>
    public class Conversations : Notificateur
    {
        private List<Conversation> _listeConversations;

        /// <summary>
        /// Obtient la liste des conversations.
        /// </summary>
        public List<Conversation> listConversations
        {
            get { return new List<Conversation>(_listeConversations); }
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Conversations"/>.
        /// </summary>
        public Conversations()
        {
            _listeConversations = new List<Conversation>();
        }

        /// <summary>
        /// Ajoute une nouvelle conversation à la liste des conversations.
        /// </summary>
        /// <param name="conversation">La conversation à ajouter.</param>
        public void AjouterConversation(Conversation conversation)
        {
            _listeConversations.Add(conversation);
            // Notifie que la liste des conversations a changé
            Notifier(nameof(listConversations));
        }

        /// <summary>
        /// Remplace la liste actuelle des conversations par une nouvelle liste.
        /// </summary>
        /// <param name="list">La nouvelle liste de conversations.</param>
        public void SetConversations(IEnumerable<Conversation> list)
        {
            _listeConversations.Clear();
            if(list == null)
            {
                _listeConversations = new List<Conversation>();
            }
            else
            {
                foreach (Conversation conversation in list)
                {
                    _listeConversations.Add(conversation);
                }
            }
            
            // Notifie que la liste des conversations a changé
            Notifier(nameof(listConversations));
        }
    }
}
