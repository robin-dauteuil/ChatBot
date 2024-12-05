using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using Serveur.Services.EnvoiMessage;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Service permettant l'envoi et la réception de messages par e-mail.
    /// Implémente les méthodes définies dans la classe abstraite <see cref="MailServiceBase"/>.
    /// </summary>
    public class MessageMailService : MailServiceBase
    {
        private const string EmailExpediteur = "undinerplusqueparfaitdijon@gmail.com";
        private const string MotDePasse = "rgwu fuph yjgw ncde";
        private const string SmtpServeur = "smtp.gmail.com";
        private const int SmtpPort = 587;
        private const string ImapServeur = "imap.gmail.com";
        private const int ImapPort = 993;

        private readonly SmtpClient smtpClient;

        /// <summary>
        /// Initialise les configurations pour le service de messagerie.
        /// </summary>
        public MessageMailService()
        {
            smtpClient = ConfigurerSmtpClient();
        }

        /// <summary>
        /// Configure et retourne un client SMTP.
        /// </summary>
        /// <returns>Une instance configurée de <see cref="SmtpClient"/>.</returns>
        private SmtpClient ConfigurerSmtpClient()
        {
            var client = new SmtpClient(SmtpServeur, SmtpPort)
            {
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(EmailExpediteur, MotDePasse),
                Timeout = 30000 // Timeout en millisecondes
            };
            return client;
        }

        /// <summary>
        /// Envoie un mail au prospect.
        /// </summary>
        /// <param name="objectMail">Sujet de l'email.</param>
        /// <param name="contenu">Corps de l'email.</param>
        /// <param name="prospect">Destinataire de l'email.</param>
        /// <returns>True si l'email a été envoyé avec succès, false sinon.</returns>
        public override bool EnvoyerMail(string objectMail, string contenu, Prospect prospect)
        {

            bool envoi = false;
            if (MailEstValide(prospect.mail))
            {
                using (var smtpClient = ConfigurerSmtpClient()) // Crée une instance locale
                {
                    try
                    {
                        var message = new MailMessage
                        {
                            From = new MailAddress(EmailExpediteur),
                            Subject = objectMail,
                            Body = FormaterMessage(prospect, contenu),
                        };
                        message.To.Add(prospect.mail);

                        smtpClient.Send(message);
                        envoi = true;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Erreur lors de l'envoi de l'email : {ex.Message}");
                        envoi = false;
                    }
                }
            }
            
            return envoi;
        }

        /// <summary>
        /// Récupère les emails non lus depuis la boîte de réception.
        /// </summary>
        /// <returns>Liste des messages non lus.</returns>
        public override List<MessageMail> RecupererMailsNonLus()
        {
            var messages = new List<MessageMail>();

            try
            {
                using (var client = new ImapClient())
                {
                    client.Connect(ImapServeur, ImapPort, true);
                    client.Authenticate(EmailExpediteur, MotDePasse);

                    var inbox = client.Inbox;
                    inbox.Open(FolderAccess.ReadWrite);

                    var uidsNonLus = inbox.Search(SearchQuery.NotSeen);
                    foreach (var uid in uidsNonLus)
                    {
                        var mailMessage = inbox.GetMessage(uid);

                        var message = new MessageMail
                        {
                            id = (int)uid.Id,
                            contenu = RecupererPremiereLigne(mailMessage.TextBody),
                            date = mailMessage.Date.DateTime,
                            envoyeParProspect = true,
                            estImage = false,
                            Expediteur = mailMessage.From.Mailboxes.FirstOrDefault()?.Address ?? string.Empty
                        };

                        messages.Add(message);
                        inbox.SetFlags(uid, MessageFlags.Seen, true); // Marquer comme lu
                    }

                    client.Disconnect(true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des mails : {ex.Message}");
            }

            return messages;
        }

        

        

    }
}
