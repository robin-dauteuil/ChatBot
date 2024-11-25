using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    internal interface IParser
    {

        public ENUM_REPONSES ConvertMessageToResponse(string value);


    }
}
