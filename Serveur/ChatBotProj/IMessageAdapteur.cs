using Model;
using Serveur.Model.Prospects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ChatBotProj
{
    internal interface IMessageAdapteur
    {
        public void EnvoyerMessage(string message, Prospect prospect);


        public string RecevoirMessage();

    }
}
