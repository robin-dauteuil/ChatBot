using Client.Model.Conversationss;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace Client.VueModel.Conversationss
{
    /// <summary>
    /// Vue-Modèle lié à la conversation
    /// </summary>
    public class ConversationVM : Notificateur
    {
        private Conversation _model;
        private readonly ObservableCollection<MessageVM> _messages;
        private QuestionVM _questionActuelle;

        /// <summary>
        /// Modèle de la conversation
        /// </summary>
        public Conversation model { get => _model; }

        /// <summary>
        /// Id de la conversation
        /// </summary>
        public int id { get => _model.id; }

        /// <summary>
        /// Etat de la conversation
        /// </summary>
        public EtatConversation etat { get => _model.etat; }

        /// <summary>
        /// Liste des messages de la conversation
        /// </summary>
        public IEnumerable<MessageVM> messages { get => _messages; }

        /// <summary>
        /// Question actuelle de la conversation dans le scénario
        /// </summary>
        public QuestionVM questionActuelle { get => _questionActuelle; set => _questionActuelle = value; }

        /// <summary>
        /// Date du dernier message
        /// </summary>
        public DateTime dateDernierMessage
        {
            get
            {
                DateTime date = default;
                if (_messages.Count != 0)
                {
                    MessageVM dernierMessage = _messages.OrderByDescending(m => m.Date).First();
                    date = dernierMessage.Date;
                }
                return date;
            }
        }

        /// <summary>
        /// Crée une istance de la classe ConversationVM
        /// </summary>
        /// <param name="model">Modèle</param>
        public ConversationVM(Conversation model)
        {
            this._model = model;
            this._messages = new ObservableCollection<MessageVM>(_model.messages.Select(m => new MessageVM(m)));
            this._questionActuelle = new QuestionVM(_model.questionActuelle);
            this._model.PropertyChanged += Model_PropertyChanged;
        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_model.messages))
            {
                _messages.Clear();
                foreach (var message in _model.messages)
                {
                    _messages.Add(new MessageVM(message));
                }
            }
            else if (e.PropertyName == nameof(_model.questionActuelle))
            {
                _questionActuelle = new QuestionVM(_model.questionActuelle);
            }
            if (e.PropertyName != null) Notifier(e.PropertyName);
        }
    }
}
