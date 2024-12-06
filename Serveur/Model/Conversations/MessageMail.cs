namespace Serveur.Model.Conversations
{
    /// <summary>
    /// Représente un message reçu par e-mail, héritant des propriétés générales de la classe <see cref="Message"/>.
    /// </summary>
    public class MessageMail : Message
    {
        private string expediteur;

        /// <summary>
        /// Adresse e-mail de l'expéditeur du message.
        /// </summary>
        public string Expediteur
        {
            get => expediteur;
            set => expediteur = value;
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="MessageMail"/>.
        /// </summary>
        public MessageMail() : base()
        {
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="MessageMail"/> avec les informations fournies.
        /// </summary>
        /// <param name="id">Identifiant du message.</param>
        /// <param name="contenu">Contenu du message.</param>
        /// <param name="date">Date de réception ou d'envoi du message.</param>
        /// <param name="envoyeParProspect">Indique si le message a été envoyé par un prospect.</param>
        /// <param name="estImage">Indique si le message contient une image.</param>
        /// <param name="expediteur">Adresse e-mail de l'expéditeur.</param>
        public MessageMail(int id, string contenu, DateTime date, bool envoyeParProspect, bool estImage, string expediteur)
            : base(id, contenu, date, envoyeParProspect, estImage)
        {
            this.expediteur = expediteur;
        }

        /// <summary>
        /// Retourne une représentation sous forme de chaîne de l'objet <see cref="MessageMail"/>.
        /// </summary>
        /// <returns>Une chaîne représentant le message e-mail.</returns>
        public override string ToString()
        {
            return $"Expéditeur: {Expediteur}, Contenu: {contenu}, Date: {date}";
        }
    }
}
