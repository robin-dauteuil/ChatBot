using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Campagnes
{
    /// <summary>
    /// Interface pour la gestion des campagnes dans la base de données.
    /// </summary>
    public interface ICampagneDAO
    {
        /// <summary>
        /// Crée une nouvelle campagne dans la base de données et initialise les conversations associées
        /// pour un scénario donné et un prospect.
        /// </summary>
        /// <param name="scenario">Le scénario utilisé pour la campagne.</param>
        /// <param name="prospect">Le prospect associé à la campagne.</param>
        /// <param name="nomCampagne">Le nom de la campagne à créer.</param>
        /// <returns>Un <see cref="Task"/> représentant l'opération asynchrone. 
        /// Renvoie <c>true</c> si la campagne a été créée avec succès, sinon <c>false</c>.</returns>
        Task<bool> CreerCampagneAvecConversations(Scenario scenario, Prospect prospect, string nomCampagne);

        /// <summary>
        /// Récupère le nom de la campagne associée à la conversation.
        /// </summary>
        /// <param name="idConversation">id de la conversation</param>
        /// <returns>la campagne auquelle elle appartient</returns>
        Task<string?> RecupererNomCampagneDepuisConversation(int idConversation);
    }
}
