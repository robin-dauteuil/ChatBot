using Serveur.Model.Scenarios;
using System;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Classe principale représentant le chatbot. 
    /// Elle gère la logique pour déterminer la prochaine question à poser dans un scénario.
    /// </summary>
    internal class ChatBot
    {
        /// <summary>
        /// Récupère la question suivante dans le scénario en fonction de la réponse donnée.
        /// </summary>
        /// <param name="question">La question actuelle dans le scénario.</param>
        /// <param name="reponse">La réponse donnée par le prospect ou l'utilisateur.</param>
        /// <returns>La prochaine question à poser dans le scénario.</returns>
        /// <exception cref="ExceptionFinScenario">
        /// Levée si la question actuelle n'a pas de transitions valides ou si la réponse indique la fin du scénario.
        /// </exception>
        public Question RecupererQuestionSuivante(Question question, string reponse)
        {
            // Utilise la méthode de la classe Question pour déterminer la prochaine question
            return question.PasserSuivante(reponse);
        }
    }
}
