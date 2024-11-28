
using Client.Model.Prospectss;
using Client.Model.Scenarioss;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.DTO
{
    public class CampagneDTO
    {
        public Scenario Scenario { get; set; }
        public List<Prospect> Prospects { get; set; }
        public string NomCampagne { get; set; }
    }
}
