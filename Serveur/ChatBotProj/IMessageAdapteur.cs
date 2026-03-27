using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Interface d�finissant les m�thodes d'adaptation pour l'envoi et la r�ception de messages dans le contexte du chatbot.
    /// </summary>
    internal interface IMessageAdapteur
    {
        /// <summary>
        /// Envoie un message � un prospect sp�cifique.
        /// </summary>
        /// <param name="message">Le contenu du message � envoyer.</param>
        /// <param name="prospect">Le prospect � qui le message est destin�.</param>
        void EnvoyerMessage(string objectMail,Question messageEtReponses, Prospect prospect);

        /// <summary>
        /// Re�oit un message. Utilis� pour capturer la r�ponse d'un prospect.
        /// </summary>
        /// <returns>Le message re�u sous forme de cha�ne.</returns>
        Task<List<(Prospect, Message)>> RecupererMessage();



    }
}
