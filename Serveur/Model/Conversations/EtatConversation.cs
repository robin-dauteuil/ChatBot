using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Conversations
{
    /// <summary>
    /// Représente l'état d'une conversation.
    /// </summary>
    public enum EtatConversation
    {
        /// <summary>
        /// La conversation n'a pas encore commencé
        /// </summary>
        PasCommencee,

        /// <summary>
        /// La conversation est en cours
        /// </summary>
        EnCours,

        /// <summary>
        /// La conversation est terminée
        /// </summary>
        Terminee
    }
}
