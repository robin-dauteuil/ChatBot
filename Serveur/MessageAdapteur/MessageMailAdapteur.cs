using Serveur.Data;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using Serveur.Model.Prospects.ExceptionProspect;
using Serveur.Model.Scenarios;
using Serveur.Services.EnvoiMessage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Adapteur pour gérer l'envoi et la réception des messages via email.
    /// </summary>
    public class MessageMailAdapteur : IMessageAdapteur
    {
        private ProspectManager prospectManager;
        private readonly MailServiceBase mailService = new MessageMailService();


        /// <summary>
        /// Constructeur de l'adapteur de message par email.
        /// </summary>
        /// <param name="prospectManager">gestionnaire de prospect</param>
        public MessageMailAdapteur(ProspectManager prospectManager)
        {
            this.prospectManager = prospectManager;
        }

        /// <summary>
        /// Envoie un message par email à un prospect dans le cadre d'une campagne.
        /// </summary>
        /// <param name="nomCampagne">Nom de la campagne associée au message.</param>
        /// <param name="message">Contenu du message à envoyer.</param>
        /// <param name="prospect">Prospect destinataire du message.</param>
        public void EnvoyerMessage(string nomCampagne, Question messageEtReponses, Prospect prospect)
        {
            
                mailService.EnvoyerMail(nomCampagne, messageEtReponses, prospect);
            
        }

        /// <summary>
        /// Récupère les messages non lus associés à des prospects, en liant chaque message à un prospect correspondant.
        /// </summary>
        /// <remarks>
        /// Cette méthode utilise les emails non lus récupérés par le service de messagerie.
        /// Si un prospect correspondant à un email ne peut pas être trouvé, un email d'erreur est envoyé à l'expéditeur.
        /// </remarks>
        /// <returns>
        /// Une liste de tuples contenant un <see cref="Prospect"/> et un <see cref="Message"/>.
        /// </returns>
        public async Task<List<(Prospect, Message)>> RecupererMessage()

        {
            var coupleMessageProspect = new List<(Prospect, Message)>();

            foreach (MessageMail mail in mailService.RecupererMailsNonLus())
            {
                try
                {
                    // Récupérer le prospect correspondant à l'adresse email de l'expéditeur
                    Prospect prospect = await RecupererProspect(mail.Expediteur);

                    // Ajouter le tuple prospect-message à la liste
                    coupleMessageProspect.Add((prospect, mail));
                }
                catch (ExceptionProspectNonTrouve)
                {
                    List<string> messageErreur = new List<string>();
                    messageErreur.Add(Ressources.StringsServeur.erreurMail.ToString());
                    mailService.EnvoyerMail(Ressources.StringsServeur.erreur,messageErreur , new Prospect { mail = mail.Expediteur });

                }
            }

            return coupleMessageProspect;
        }

        /// <summary>
        /// Récupère un prospect à partir de son adresse email.
        /// </summary>
        /// <param name="mail">Adresse email du prospect.</param>
        /// <returns>Le prospect correspondant.</returns>
        /// /// <exception cref="ExceptionProspectNonTrouve">
        /// Levée si aucun prospect correspondant à l'adresse email n'est trouvé.
        /// </exception>
        private async Task<Prospect> RecupererProspect(string mail)
        {
            
             Prospect p = await prospectManager.RecupererProspectParEmail(mail);
            if(p == null)throw new ExceptionProspectNonTrouve();
            return p;
            
        }
    }
}
