using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        [Description("Non contacté")]
        NON_CONTACTE,

        /// <summary>
        /// Une interaction ou une démarche est en cours avec le prospect.
        /// </summary>
        [Description("En cours")]
        EN_COURS,

        /// <summary>
        /// Le prospect a accepté une proposition ou une démarche.
        /// </summary>
        [Description("Accepté")]
        ACCEPTE,

        /// <summary>
        /// Le prospect a refusé une proposition ou une démarche.
        /// </summary>
        [Description("Refusé")]
        REFUSE,

        /// <summary>
        /// Le prospect est ajouté à une liste noire et ne doit plus être contacté.
        /// </summary>
        [Description("Liste noire")]
        LISTE_NOIRE
    }
}
