namespace Serveur.Model.Conversations.ExceptionConversation
{
    /// <summary>
    /// Exception levée lorsque le prospect repond "stop", met fin à la conversation
    /// </summary>
    public class ExceptionReponseStop : Exception
    {
        public ExceptionReponseStop() : base(Ressources.StringsServeur.reponseStop) { }
    }
}

