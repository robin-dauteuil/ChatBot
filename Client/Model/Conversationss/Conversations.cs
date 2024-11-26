using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Conversationss
{
    public class Conversations : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private List<Conversation> _listeConversations;

        public List<Conversation> listConversations
        {
            get
            {
                return _listeConversations;
            }
        }

        public Conversations()
        {
            _listeConversations = new List<Conversation>();
        }

        public void AjouterConversation(Conversation conversation)
        {
            _listeConversations.Add(conversation);
            Notifier("conversations");
        }

        protected void Notifier(string nom)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nom));
        }

        public void SetConversations(IEnumerable<Conversation> list)
        {
            _listeConversations.Clear();
            foreach (Conversation conversation in list)
            {
                _listeConversations.Add(conversation);
            }
            Notifier("conversations");
        }
    }
}
