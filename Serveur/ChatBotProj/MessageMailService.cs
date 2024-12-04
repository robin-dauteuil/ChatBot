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

namespace Serveur.ChatBotProj
{
    public class MessageMailService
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
        public bool EnvoyerMail(string objectMail, string contenu, Prospect prospect)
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
        public List<Message> RecupererMailsNonLus()
        {
            var messages = new List<Message>();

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

        /// <summary>
        /// Extrait la première ligne d'un texte.
        /// </summary>
        /// <param name="texte">Texte à analyser.</param>
        /// <returns>Première ligne du texte.</returns>
        private string RecupererPremiereLigne(string texte)
        {
            if (string.IsNullOrEmpty(texte)) return string.Empty;
            var lignes = texte.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            return lignes.FirstOrDefault() ?? string.Empty;
        }

        /// <summary>
        /// Valide le format d'une adresse email.
        /// </summary>
        /// <param name="email">Adresse email à valider.</param>
        /// <returns>True si l'adresse est valide, false sinon.</returns>
        private static bool MailEstValide(string email)
        {
            const string pattern = @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$";
            return Regex.IsMatch(email, pattern);
        }


        private string FormaterMessage(Prospect prospect, string messageTemplate)
        {
            if (prospect == null || string.IsNullOrWhiteSpace(messageTemplate))
                return messageTemplate;

            // Remplacer les placeholders par les valeurs correspondantes
            return messageTemplate
                .Replace("{prenom}", prospect.prenom ?? string.Empty)
                .Replace("{nom}", prospect.nom ?? string.Empty);
        }

    }
}
