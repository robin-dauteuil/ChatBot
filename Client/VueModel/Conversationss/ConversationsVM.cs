using Client.Model.Conversationss;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Client.VueModel.Conversationss
{
    public class ConversationsVM : Notificateur
    {
        private Conversations model;

        private ObservableCollection<ConversationVM> listeConversations;

        public IEnumerable<ConversationVM> ListeConversations
        {
            get
            {
                return listeConversations;
            }
        }

        public ConversationsVM(Conversations model)
        {
            this.model = model;
            listeConversations = new ObservableCollection<ConversationVM>();
            foreach (Conversation conversation in model.listConversations)
            {
                listeConversations.Add(new ConversationVM(conversation));
            }
            this.model.PropertyChanged += Model_PropertyChanged;
        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(model.listConversations))
            {
                UpdateListeConversations();
            }
        }

        private void UpdateListeConversations()
        {
            listeConversations.Clear();
            foreach (Conversation conversation in model.listConversations)
            {
                listeConversations.Add(new ConversationVM(conversation));
            }
            Notifier(nameof(listeConversations));
        }
    }
}
