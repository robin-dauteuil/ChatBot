using Serveur.Model.Prospects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Campagnes
{
    public interface ICampagneDAO
    {
        public Task<bool> CreerCampagneAvecConversations(ChatBotProj.ScenarioChatbot scenario, List<Prospect> prospects, string nomCampagne);
    }
}
