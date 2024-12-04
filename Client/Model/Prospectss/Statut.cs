using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Client.Model.Prospectss
{
    /// <summary>
    /// Représente les différents statuts possibles pour un prospect.
    /// </summary>
    public enum Statut
    {
        /// <summary>
        /// Le prospect n'a pas encore été contacté.
        /// </summary>
        NON_CONTACTE,

        /// <summary>
        /// Une interaction ou une démarche est en cours avec le prospect.
        /// </summary>
        EN_COURS,

        /// <summary>
        /// Le prospect a accepté une proposition ou une démarche.
        /// </summary>
        ACCEPTE,

        /// <summary>
        /// Le prospect a refusé une proposition ou une démarche.
        /// </summary>
        REFUSE,

        /// <summary>
        /// Le prospect est ajouté à une liste noire et ne doit plus être contacté.
        /// </summary>
        LISTE_NOIRE
    }
}
