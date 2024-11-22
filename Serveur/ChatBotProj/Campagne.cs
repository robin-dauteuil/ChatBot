
using ChatBotProj;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    public class Campagne
    {

        private Scenario _scenario;

        private List<Prospect> _prospects;

        public Scenario scenario { get => _scenario; set => _scenario = value; }
        public List<Prospect> prospects { get => _prospects; set => _prospects = value; }
    }
}
