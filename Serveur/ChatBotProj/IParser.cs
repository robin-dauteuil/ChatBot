using System;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Interface définissant un parseur pour analyser et traiter les réponses du chatbot.
    /// </summary>
    internal interface IParser
    {
        /// <summary>
        /// Analyse une chaîne de caractères et la convertit en une réponse valide pour le chatbot.
        /// </summary>
        /// <param name="value">La chaîne de caractères à analyser.</param>
        /// <returns>La réponse interprétée sous forme de chaîne, adaptée au contexte du chatbot.</returns>
        string ParseReponse(string value);
    }
}
