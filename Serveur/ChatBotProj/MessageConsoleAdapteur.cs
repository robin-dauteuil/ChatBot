using Client.Model.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    internal class MessageConsoleAdapteur : IMessageAdapteur
    {

        private MessageConsoleService messageConsoleService = new MessageConsoleService();
        public void EnvoyerMessage(string message, Prospect prospect)
        {
            string response = messageConsoleService.EnvoyerMessageEtRecevoirReponse(prospect, message);

            ChatBotManager.Instance.RecevoirReponse(prospect, response);

        }



        public string RecevoirMessage()
        {
            throw new NotImplementedException();
        }
    }
}
