using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Serveur.ChatBotProj

{
    internal class ChatBot
    {


        public Question RecupererQuestionSuivante(Question question, string reponse)
        {
            return question.PasserSuivante(reponse);
        }
    }
}
