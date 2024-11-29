using Serveur.Model.Prospects;
using System;

namespace ChatBotProj
{
    /// <summary>
    /// Interface définissant les méthodes d'adaptation pour l'envoi et la réception de messages dans le contexte du chatbot.
    /// </summary>
    internal interface IMessageAdapteur
    {
        /// <summary>
        /// Envoie un message à un prospect spécifique.
        /// </summary>
        /// <param name="message">Le contenu du message à envoyer.</param>
        /// <param name="prospect">Le prospect à qui le message est destiné.</param>
        void EnvoyerMessage(string message, Prospect prospect);

        /// <summary>
        /// Reçoit un message. Utilisé pour capturer la réponse d'un prospect.
        /// </summary>
        /// <returns>Le message reçu sous forme de chaîne.</returns>
        string RecevoirMessage();
    }
}
