using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    internal class ChatBot
    {

        public string RecupererQuestionSuivante(ScenarioChatbot scenario,ENUM_REPONSES reponse)
        {
            return scenario.PasserQuestionSuivante(reponse).message;
        }
    }
}
