using System;

namespace Serveur.Model.Conversations.ExceptionConversation
{
    /// <summary>
    /// Exception levée lorsque le scénario atteint sa fin, quand il n'y a plus de question ou lorsque le prospect envoie stop.
    /// </summary>
    public class ExceptionFinScenario : Exception
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ExceptionFinScenario"/> avec un message par défaut.
        /// </summary>
        public ExceptionFinScenario()
            : base(Ressources.StringsServeur.scenarioTermine)
        {
        }


    }
}
