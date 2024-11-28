using ChatBotProj;
using Serveur.ChatBotProj;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;


namespace Serveur.Data
{
    public class CampagneDTO
    {
        public Scenario Scenario { get; set; }
        public List<Prospect> Prospects { get; set; }
        public string NomCampagne { get; set; }
    }
}