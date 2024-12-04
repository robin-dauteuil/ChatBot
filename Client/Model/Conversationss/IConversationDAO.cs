using Client.Model.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Client.Model.Conversationss
{

    /// <summary>
    /// Interface pour les opérations réseaux liées aux conversations.
    /// </summary>
    public interface IConversationDAO
    {

        // <summary>
        /// Récupère la liste des prospects qui ont une conversation en cours.
        /// </summary>
        /// <param name="prospects">La liste des prospects à vérifier.</param>
        /// <returns>
        /// Une tâche asynchrone qui renvoie une liste de prospects ayant une conversation en cours.
        /// Si aucun prospect n'a de conversation en cours, la liste renvoyée sera vide.
        /// </returns>
        Task<List<Prospect>> RecupererProspectsAvecConversationEnCours(List<Prospect> prospects);
    }
}
