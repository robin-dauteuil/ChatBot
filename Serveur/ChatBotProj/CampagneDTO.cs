using Client.Model.Prospectss;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;

namespace Serveur.ChatBotProj
{
    public class CampagneDTO
    {

        public Scenario Scenario { get; set; }

        public List<Prospect> Prospects { get; set; }
        public string NomCampagne { get; set; }
    }
}