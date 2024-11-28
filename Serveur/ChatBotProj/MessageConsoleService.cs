
using Serveur.Model.Prospects;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Serveur.ChatBotProj
{
    internal class MessageConsoleService
    {
        // Méthode pour envoyer un message et attendre une réponse dans la même console
        public string EnvoyerMessageEtRecevoirReponse(Prospect destinataire, string message)
        {
            // Simuler l'envoi d'un message en affichant dans la console
            Console.WriteLine($"Message envoyé à {destinataire.prenom} : {message}");

            // Simuler la réception d'une réponse dans la même console
            Console.WriteLine("Veuillez entrer une réponse : ");
            string reponse = Console.ReadLine();

            return reponse;
        }

        // Si tu veux séparer l'envoi et la réception de message
        public void EnvoyerMessage(Prospect destinataire, string message)
        {
            // Simuler l'envoi d'un message en affichant dans la console
            Console.WriteLine($"Message envoyé à {destinataire.prenom} : {message}");
        }

        public string RecevoirMessage()
        {
            // Simuler la réception d'un message depuis la console
            Console.WriteLine("Veuillez entrer un message reçu : ");
            return Console.ReadLine();  // Lire l'entrée utilisateur comme message
        }
    }

}
