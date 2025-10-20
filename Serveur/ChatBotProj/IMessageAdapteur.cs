using Client.Model.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    internal interface IMessageAdapteur
    {
        public void EnvoyerMessage(string message, Prospect prospect);


        public string RecevoirMessage();

    }
}
