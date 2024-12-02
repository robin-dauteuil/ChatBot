using Serveur.Data;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using System.Collections.Generic;

namespace Serveur.ChatBotProj
{
    public class MessageMailAdapteur : IMessageAdapteur
    {

        private MessageMailService mailService = new MessageMailService();
        

        public void EnvoyerMessage(string nomCampagne, string message, Prospect prospect)
        {
            mailService.EnvoyerMail(nomCampagne, message, prospect);
        }



        public List<(Prospect,Message)> RecupererMessage()
        {

            List < (Prospect, Message) > coupleMessageProspect = new List<(Prospect, Message)>();
            foreach (Message mail in mailService.RecupererMailsNonLus())
            {
                try
                {
                    Prospect prospect = RecupererProspect(mail.adresseExpediteur).Result;
                    coupleMessageProspect.Add((prospect, mail));
                }
                catch
                {
                    // Si le prospect n'existe pas, on ne fait rien
                }   

            }

            return coupleMessageProspect;

        }


        private async Task<Prospect> RecupererProspect(string mail)
        {
            return await ProspectManager.Instance.RecupererProspectParEmail(mail);

        }

    }
}
