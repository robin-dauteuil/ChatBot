using Serveur.ChatBotProj;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Adaptateur pour la gestion des messages via la console.
    /// Cette classe utilise le service de console pour envoyer et recevoir des messages dans le cadre d'une conversation avec un prospect.
    /// </summary>
    internal class MessageConsoleAdapteur
    {
        // Instance du service pour g�rer les interactions avec la console
        private MessageConsoleService messageConsoleService = new MessageConsoleService();

        /// <summary>
        /// Envoie un message � un prospect et traite imm�diatement la r�ponse saisie dans la console.
        /// </summary>
        /// <param name="message">Le message envoy� au prospect.</param>
        /// <param name="prospect">Le prospect destinataire du message.</param>
        public void EnvoyerMessage(string message, Prospect prospect)
        {
            // Envoie le message au prospect via la console et r�cup�re la r�ponse saisie par l'utilisateur
            string response = messageConsoleService.EnvoyerMessageEtRecevoirReponse(prospect, message);

            // Transmet la r�ponse du prospect au gestionnaire du chatbot pour traitement
            ChatBotManager.Instance.GererReponses(prospect, response);
        }

        /// <summary>
        /// Cette m�thode n'est pas impl�ment�e car l'adaptateur est centr� sur l'envoi/r�ponse.
        /// </summary>
        /// <returns>Une exception est lev�e si cette m�thode est appel�e.</returns>
        public string RecevoirMessage()
        {
            // M�thode non impl�ment�e dans ce contexte
            throw new NotImplementedException("Cette m�thode n'est pas impl�ment�e dans l'adaptateur de console.");
        }

        public List<Message> RecupererMessage()
        {
            throw new NotImplementedException();
        }
    }
}
