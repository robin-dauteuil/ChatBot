using Serveur.ChatBotProj;
using Serveur.Model.Prospects;

namespace ChatBotProj
{
    /// <summary>
    /// Adaptateur pour la gestion des messages via la console.
    /// Cette classe utilise le service de console pour envoyer et recevoir des messages dans le cadre d'une conversation avec un prospect.
    /// </summary>
    internal class MessageConsoleAdapteur : IMessageAdapteur
    {
        // Instance du service pour gérer les interactions avec la console
        private MessageConsoleService messageConsoleService = new MessageConsoleService();

        /// <summary>
        /// Envoie un message à un prospect et traite immédiatement la réponse saisie dans la console.
        /// </summary>
        /// <param name="message">Le message envoyé au prospect.</param>
        /// <param name="prospect">Le prospect destinataire du message.</param>
        public void EnvoyerMessage(string message, Prospect prospect)
        {
            // Envoie le message au prospect via la console et récupère la réponse saisie par l'utilisateur
            string response = messageConsoleService.EnvoyerMessageEtRecevoirReponse(prospect, message);

            // Transmet la réponse du prospect au gestionnaire du chatbot pour traitement
            ChatBotManager.Instance.RecevoirReponse(prospect, response);
        }

        /// <summary>
        /// Cette méthode n'est pas implémentée car l'adaptateur est centré sur l'envoi/réponse.
        /// </summary>
        /// <returns>Une exception est levée si cette méthode est appelée.</returns>
        public string RecevoirMessage()
        {
            // Méthode non implémentée dans ce contexte
            throw new NotImplementedException("Cette méthode n'est pas implémentée dans l'adaptateur de console.");
        }
    }
}
