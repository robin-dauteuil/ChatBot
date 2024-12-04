using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;

namespace Serveur.Model.Conversations
{
    /// <summary>
    /// Interface pour les opérations de données associées aux conversations.
    /// Définit les méthodes pour interagir avec les conversations dans la base de données.
    /// </summary>
    public interface IConversationDAO
    {
        /// <summary>
        /// Récupère la conversation en cours pour un prospect donné.
        /// </summary>
        /// <param name="idProspect">L'ID du prospect pour lequel récupérer la conversation.</param>
        /// <returns>
        /// Une instance de <see cref="Conversation"/> si une conversation active est trouvée pour le prospect ;
        /// </returns>
        Task<Conversation?> RecupererConversationProspectEnCours(int idProspect);

        /// <summary>
        /// Met à jour la question actuelle d'une conversation donnée dans la base de données.
        /// </summary>
        /// <param name="conversation">La conversation à mettre à jour.</param>
        /// <param name="question">La nouvelle question actuelle à associer à la conversation.</param>
        /// <returns>
        /// Un booléen indiquant si la mise à jour a été effectuée avec succès.
        /// </returns>
        Task<bool> MettreAJourQuestionActuelle(Conversation conversation, Question question);


        /// <summary>
        /// Insère un message envoyé par un prospect dans la table Messages.
        /// </summary>
        /// <param name="contenuMessage">Le contenu du message.</param>
        /// <param name="conversation">La conversation associée au message.</param>
        /// <returns>True si l'insertion est réussie, false sinon.</returns>
        public Task<bool> InsererMessageProspect(string contenuMessage, Conversation conversation);



        /// <summary>
        /// Insère un message envoyé par une autre source (chatbot, conseiller, etc.) dans la table Messages.
        /// </summary>
        /// <param name="contenuMessage">Le contenu du message.</param>
        /// <param name="conversation">La conversation associée au message.</param>
        /// <returns>True si l'insertion est réussie, false sinon.</returns>
        public Task<bool> InsererMessageChatBot(string contenuMessage, Conversation conversation);


        Task<Conversation?> RecupererConversationParEmail(string email);



        Task<bool> TerminerConversationEtMettreAJourStatut(int idProspect, Statut nouveauStatut);

        Task<bool> VerifierSiReponseAttendue(Conversation conversation);


    }

}
