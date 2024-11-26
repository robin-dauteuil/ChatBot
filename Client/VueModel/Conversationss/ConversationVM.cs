using Client.Model.Conversationss;
using Client.Model.Prospectss;
using Client.Model.Scenarioss;
using Microsoft.Xaml.Behaviors.Core;
using System.ComponentModel;
using System.Windows.Input;

namespace Client.VueModel.Conversationss
{
    public class ConversationVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Conversation model;

        public Conversation Model { get => model; }

        public int Id { get => model.id; }
        public EtatConversation Etat { get => model.etat; }
        public List<Message> Messages { get => model.messages; }
        public Question QuestionActuelle { get => model.questionActuelle; }


        public string MessageTexte { get; set; }

        public ICommand Envoi_Commande { get => new ActionCommand(() => EnvoyerMessage()); }

        /// <summary>
        /// Vue-Modèle lié à la
        /// </summary>
        public ConversationVM(Conversation model)
        {
            this.model = model;
            this.model.PropertyChanged += Model_PropertyChanged;
        }


        /// <summary>
        /// Envoie le message à l'API
        /// </summary>
        private void EnvoyerMessage()
        {
            if (!string.IsNullOrWhiteSpace(MessageTexte))
            {
                //wip
            }
        }

        protected void Notifier(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != null) Notifier(e.PropertyName);
        }
    }
}
