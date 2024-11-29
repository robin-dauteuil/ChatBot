using System;

namespace ChatBotProj
{
    /// <summary>
    /// Exception levée lorsque le scénario atteint sa fin, quand il n'y a plus de question ou lorsque le prospect envoie stop.
    /// </summary>
    internal class ExceptionFinScenario : Exception
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ExceptionFinScenario"/> avec un message par défaut.
        /// </summary>
        public ExceptionFinScenario()
            : base("Le scénario est terminé.")
        {
        }


    }
}
