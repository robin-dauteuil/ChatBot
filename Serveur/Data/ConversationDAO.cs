using Serveur.Data.ConnexionBDD;
using Serveur.Model.Conversations;

namespace Serveur.Data
{
    public class ConversationDAO : IConversationDAO
    {
        private IBDDConnector _connector = new BDDConnectorSQLite();
        public ConversationDAO()
        {
        }
    }
}
