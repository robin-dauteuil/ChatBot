using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot
{
    internal class ChatBot
    {

        private Scenario scenario;



        public void InitierConversation(Scenario scenario)
        {
            
            this.scenario.PasserQuestionSuivante(ENUM_REPONSES.OUI);
        }
    }
}
