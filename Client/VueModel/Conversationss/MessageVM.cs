using Client.Model.Conversationss;

namespace Client.VueModel.Conversationss
{
    /// <summary>
    /// Vue-modèle lié au message
    /// </summary>
    public class MessageVM : Notificateur
    {
        private Message model;

        /// <summary>
        /// Modèle du message
        /// </summary>
        public Message Model { get => model; }

        /// <summary>
        /// Identifiant du message
        /// </summary>
        public int Id { get => model.id; }

        /// <summary>
        /// Texte du message
        /// </summary>
        public string Texte
        {
            get => model.contenu;
            set
            {
                model.contenu = value;
                Notifier();
            }
        }

        /// <summary>
        /// date du message
        /// </summary>
        public DateTime Date
        {
            get => model.date;
        }

        public String DateFormatee
        {
            get => model.date.ToString("dd/MM/yyyy HH:mm");
        }

        /// <summary>
        /// Indique si le message est reçu (vrai) ou envoyé (faux)
        /// </summary>
        public bool EstRecu { get => model.envoyeParProspect; }

        /// <summary>
        /// Indique si le message est une image
        /// </summary>
        public bool EstImage { get => model.estImage; }

        /// <summary>
        /// Crée une instance de la classe MessageVM
        /// </summary>
        /// <param name="model">Modèle</param>
        public MessageVM(Message model)
        {
            this.model = model;
        }
    }
}
