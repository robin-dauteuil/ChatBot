using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot
{
    internal interface IMessageAdapteur
    {
        public void EnvoyerMessage(string message);


        public string RecevoirMessage();

    }
}
