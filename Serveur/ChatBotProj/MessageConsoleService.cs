using Serveur.Model.Prospects;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Service de console pour simuler l'envoi et la réception de messages dans une conversation avec un prospect.
    /// </summary>
    internal class MessageConsoleService
    {
        /// <summary>
        /// Envoie un message à un prospect et simule la réception immédiate d'une réponse via la console.
        /// </summary>
        /// <param name="destinataire">Le prospect à qui le message est envoyé.</param>
        /// <param name="message">Le contenu du message envoyé.</param>
        /// <returns>La réponse simulée saisie par l'utilisateur dans la console.</returns>
        public string EnvoyerMessageEtRecevoirReponse(Prospect destinataire, string message)
        {
            // Simuler l'envoi d'un message en affichant dans la console
            Console.WriteLine($"Message envoyé à {destinataire.prenom} : {message}");

            // Simuler la réception d'une réponse dans la console
            Console.WriteLine("Veuillez entrer une réponse : ");
            string reponse = Console.ReadLine();

            return reponse; // Retourne la réponse saisie
        }

        /// <summary>
        /// Envoie un message à un prospect sans attendre de réponse.
        /// </summary>
        /// <param name="destinataire">Le prospect à qui le message est envoyé.</param>
        /// <param name="message">Le contenu du message envoyé.</param>
        public void EnvoyerMessage(Prospect destinataire, string message)
        {
            // Simuler l'envoi d'un message en affichant dans la console
            Console.WriteLine($"Message envoyé à {destinataire.prenom} : {message}");
        }

        /// <summary>
        /// Simule la réception d'un message via la console.
        /// </summary>
        /// <returns>Le contenu du message reçu (saisi par l'utilisateur).</returns>
        public string RecevoirMessage()
        {
            // Simuler la réception d'un message depuis la console
            Console.WriteLine("Veuillez entrer un message reçu : ");
            return Console.ReadLine(); // Lire et retourner l'entrée utilisateur comme message
        }
    }
}
