namespace Serveur.Model.Conversations.ExceptionConversation
{
    public class ExceptionReponseInvalide : Exception
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ExceptionFinScenario"/> avec un message par défaut.
        /// </summary>
        public ExceptionReponseInvalide()
            : base(Ressources.StringsServeur.reponseInvalide)
        {
        }


    }
}
