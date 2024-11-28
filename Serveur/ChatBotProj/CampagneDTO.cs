
using ChatBotProj;
using Model;

using Serveur.Model.Prospects;


namespace Serveur.ChatBotProj
{
    public class CampagneDTO
    {
        public Scenario Scenario { get; set; }
        public List<Prospect> Prospects { get; set; }
        public string NomCampagne { get; set; }
    }
}