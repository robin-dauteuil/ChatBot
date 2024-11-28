using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Campagnes
{
    public interface ICampagneDAO
    {
        public Task<bool> CreerCampagneAvecConversations(Scenario scenario, List<Prospect> prospects, string nomCampagne);
    }
}
