using Client;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Serveur.Services.EnvoiMessage
{
    /// <summary>
    /// Classe abstraite définissant les fonctionnalités de base pour les services d'envoi et de réception de messages.
    /// Cette classe est conçue pour être dérivée afin de fournir une implémentation spécifique (par exemple, envoi de mails, SMS, etc.).
    /// </summary>
    public abstract class MailServiceBase
    {

        /// <summary>
        /// Envoie un mail au prospect.
        /// </summary>
        /// <param name="objectMail">Sujet de l'email.</param>
        /// <param name="contenu">Corps de l'email.</param>
        /// <param name="prospect">Destinataire de l'email.</param>
        /// <returns>True si l'email a été envoyé avec succès, false sinon.</returns>
        public abstract bool EnvoyerMail(string objectMail, List<string> contenuEtReponses, Prospect prospect);

        /// <summary>
        /// Récupère les emails non lus depuis la boîte de réception.
        /// </summary>
        /// <returns>Liste des messages non lus.</returns>
        public abstract List<MessageMail> RecupererMailsNonLus();

        /// <summary>
        /// Extrait la première ligne d'un texte.
        /// </summary>
        /// <param name="texte">Texte à analyser.</param>
        /// <returns>Première ligne du texte.</returns>
        protected string RecupererPremiereLigne(string texte)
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
        protected bool MailEstValide(string email)
        {
            const string pattern = @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$";
            return Regex.IsMatch(email, pattern);
        }

        /// <summary>
        /// Formate un message en remplaçant les placeholders par les informations du prospect.
        /// </summary>
        /// <param name="prospect">Le prospect contenant les informations.</param>
        /// <param name="messageTemplate">Le modèle de message avec des placeholders.</param>
        /// <returns>Le message formaté.</returns>
        protected string FormaterMessageAvecNom(Prospect prospect, string messageTemplate)
        {
            if (prospect == null || string.IsNullOrWhiteSpace(messageTemplate))
                return messageTemplate;

            // Remplacer les placeholders par les valeurs correspondantes
            return messageTemplate
                .Replace("{prénom}", prospect.prenom ?? string.Empty)
                .Replace("{nom}", prospect.nom ?? string.Empty);
        }

        protected string FormaterQuestionHtml(Prospect prospect, List<string> contenuEtReponses)
        {
            var html = FormaterMessageAvecNom(prospect, contenuEtReponses[0]); // Le message principal
            //html += "<form method='post' action='/EnvoyerReponse' onsubmit=\"return confirmerSoumission()\"><fieldset><legend>Choisissez une réponse :</legend>";

            int index = 0; // pour créer un ID si tu n'as pas d'ID explicite
            foreach (var ligne in contenuEtReponses.Skip(1))
            {
                string message = FormaterMessageAvecNom(prospect, ligne);
                string optionId = index.ToString(); // ou ligne.Id si tu as un vrai ID

                // Encode l'ID pour l'URL
                string urlOptionId = Uri.EscapeDataString(optionId);

                // URL cible où tu traites la réponse
                string lien = Constants.API_URL+"/reponse?prospect={prospect.idProspect}&option={urlOptionId}";

                // Bouton stylé
                html += $@"
                <p>
                    <a href=""{lien}"" style=""display:inline-block;
                                              padding:10px 20px;
                                              margin:5px 0;
                                              background-color:#4CAF50;
                                              color:white;
                                              text-decoration:none;
                                              border-radius:5px;
                                              font-family:Arial, sans-serif;"">
                        {message}
                    </a>
                </p>";

                index++;
            }
            return html;

        }
    }
}
