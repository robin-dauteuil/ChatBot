using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Serveur.Model.Prospects
{
    /// <summary>
    /// Représente les différents statuts qu'un prospect peut avoir dans le système.
    /// Ces statuts définissent l'état actuel d'un prospect au sein du processus de prospection.
    /// </summary>
    public enum Statut
    {
        /// <summary>
        /// Le prospect n'a pas encore été contacté.
        /// </summary>
        NON_CONTACTE,

        /// <summary>
        /// Une interaction avec le prospect est en cours.
        /// </summary>
        EN_COURS,

        /// <summary>
        /// Le prospect a accepté de poursuivre ou a répondu positivement.
        /// </summary>
        ACCEPTE,

        /// <summary>
        /// Le prospect a refusé ou s'est désisté.
        /// </summary>
        REFUSE,

        /// <summary>
        /// Le prospect est sur liste noire et ne doit pas être contacté.
        /// </summary>
        LISTE_NOIRE
    }
}
