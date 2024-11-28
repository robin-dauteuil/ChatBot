namespace Serveur.Model.Conversations
{
    public interface IConversationDAO
    {

        Task<Conversation?> RecupererConversationProspect(int idProspect);
    }
}
