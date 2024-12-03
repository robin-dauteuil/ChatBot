using Client.Model.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Client.Model.Conversationss
{
    public interface IConversationDAO
    {

        Task<List<Prospect>> RecupererProspectsAvecConversationEnCours(List<Prospect> prospects);
    }
}
