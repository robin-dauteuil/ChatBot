using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBotProj
{
    internal class ChatBot
    {

        public string RecupererQuestionSuivante(Scenario scenario,string reponse)
        {
            return scenario.PasserQuestionSuivante(reponse).message;
        }
    }
}
