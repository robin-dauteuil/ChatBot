using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using Org.BouncyCastle.Crypto.Macs;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using MailKit;
using MailKit.Net.Imap;
using Serveur.Model.Prospects;
using Serveur.Model.Conversations;
using MailKit.Search;
namespace Serveur.ChatBotProj
{
    public class MessageMailService
    {
        private SmtpClient client = new SmtpClient("smtp.gmail.com", 587);


        public MessageMailService()
        {
            this.client.EnableSsl = true;
            this.client.DeliveryMethod = SmtpDeliveryMethod.Network;
            this.client.UseDefaultCredentials = false;
            this.client.Credentials = new NetworkCredential("undinerplusqueparfaitdijon@gmail.com", "cvaz vtur xcwm cmhd");
            this.client.Timeout = 20000;    
        }




        /// <summary>
        /// envoie un mail
        /// </summary>
        /// <param name="subject">objet</param>
        /// <param name="contenu">contenu</param>
        /// <param name="listAdress">destinataires</param>
        /// <returns></returns>
        public bool EnvoyerMail(string objectMail, string contenu, Prospect prospect)
        {
            bool emailSent = false;

            
            if (MailEstValide(prospect.mail))
            {
                try
                {
                    MailMessage msgObject = new MailMessage();
                    msgObject.To.Add(prospect.mail);
                    msgObject.From = new MailAddress("undinerplusqueparfaitdijon@gmail.com");
                    msgObject.Subject = objectMail;
                    msgObject.Body = prospect.prenom + " " + contenu;
                    client.Send(msgObject);

                    emailSent = true; // Au moins un email a été envoyé avec succès
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erreur lors de l'envoi de l'email : " + ex.Message);
                }
                
            }
            

            return emailSent;
        }


        public List<Message> RecupererMailsNonLus()
        {
            var messages = new List<Message>();

            try
            {
                // Connexion au serveur IMAP
                using (var client = new ImapClient())
                {
                    client.Connect("imap.gmail.com", 993, true);
                    client.Authenticate("undinerplusqueparfaitdijon@gmail.com", "cvaz vtur xcwm cmhd");

                    // Accéder à la boîte de réception en mode lecture/écriture
                    var inbox = client.Inbox;
                    inbox.Open(FolderAccess.ReadWrite); // Mode ReadWrite pour marquer les mails comme lus

                    Console.WriteLine("Total messages: {0}", inbox.Count);

                    // Rechercher uniquement les mails non lus
                    var uidsNonLus = inbox.Search(SearchQuery.NotSeen);

                    Console.WriteLine($"Nombre de mails non lus : {uidsNonLus.Count}");

                    // Parcourir les mails non lus
                    foreach (var uid in uidsNonLus)
                    {
                        var mailMessage = inbox.GetMessage(uid);

                        // Créer un objet Message à partir du mail récupéré
                        var message = new MessageMail
                        {
                            id = (int)uid.Id,
                            contenu = RecupererPremiereLigne( mailMessage.TextBody),
                            date = mailMessage.Date.DateTime,
                            envoyeParProspect = true,
                            estImage = false,
                            Expediteur = mailMessage.From.Mailboxes.FirstOrDefault()?.Address ?? string.Empty
                        };

                        messages.Add(message);

                        // Marquer le mail comme lu
                        inbox.SetFlags(uid, MessageFlags.Seen, true);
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

        private string RecupererPremiereLigne(string texte)
        {
            if (string.IsNullOrEmpty(texte))
                return string.Empty;

            // Diviser le texte en lignes
            string[] lignes = texte.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            // Retourner la première ligne si elle existe
            return lignes.Length > 0 ? lignes[0] : string.Empty;
        }



        /// <summary>
        /// verifie si un mail est valide
        /// </summary>
        /// <param name="email">email à vérifier</param>
        /// <returns>vrai si le mail est valide</returns>
        static bool MailEstValide(string email)
        {
            // Expression régulière pour valider une adresse e-mail
            string pattern = @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$";

            // Vérifier si l'adresse e-mail correspond au format
            return Regex.IsMatch(email, pattern);
        }


       
    }
}
