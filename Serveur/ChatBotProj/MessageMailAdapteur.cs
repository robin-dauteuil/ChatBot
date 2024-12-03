using Serveur.Data;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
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
        private readonly MessageMailService mailService = new MessageMailService();

        /// <summary>
        /// Envoie un message par email à un prospect dans le cadre d'une campagne.
        /// </summary>
        /// <param name="nomCampagne">Nom de la campagne associée au message.</param>
        /// <param name="message">Contenu du message à envoyer.</param>
        /// <param name="prospect">Prospect destinataire du message.</param>
        public void EnvoyerMessage(string nomCampagne, string message, Prospect prospect)
        {
            try
            {
                mailService.EnvoyerMail(nomCampagne, message, prospect);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'envoi du mail au prospect {prospect.nom} : {ex.Message}");
            }
        }

        /// <summary>
        /// Récupère les messages non lus associés à des prospects.
        /// </summary>
        /// <returns>Une liste de tuples contenant un prospect et un message.</returns>
        public List<(Prospect, Message)> RecupererMessage()
        {
            var coupleMessageProspect = new List<(Prospect, Message)>();

            foreach (MessageMail mail in mailService.RecupererMailsNonLus())
            {
                try
                {
                    // Récupérer le prospect correspondant à l'adresse email de l'expéditeur
                    Prospect prospect = RecupererProspect(mail.Expediteur).Result;

                    // Ajouter le tuple prospect-message à la liste
                    coupleMessageProspect.Add((prospect, mail));
                }
                catch (Exception ex)
                {
                    // Ignorer les erreurs et les journaliser
                    Console.WriteLine($"Erreur lors du traitement du mail de {mail.Expediteur} : {ex.Message}");
                }
            }

            return coupleMessageProspect;
        }

        /// <summary>
        /// Récupère un prospect à partir de son adresse email.
        /// </summary>
        /// <param name="mail">Adresse email du prospect.</param>
        /// <returns>Le prospect correspondant.</returns>
        private async Task<Prospect> RecupererProspect(string mail)
        {
            try
            {
                return await ProspectManager.Instance.RecupererProspectParEmail(mail);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération du prospect avec l'email {mail} : {ex.Message}");
                throw; // Relance l'exception pour être capturée dans le contexte appelant
            }
        }
    }
}
