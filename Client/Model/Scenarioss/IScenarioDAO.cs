
using Client.Model.Campagness;
using Client.Reseau;
using Client.Reseau.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
    /// <summary>
    /// Interface pour la gestion des scénarios.
    /// Fournit des méthodes pour récupérer, enregistrer et déclencher des campagnes associées aux scénarios.
    /// </summary>
    public interface IScenarioDAO
    {
        /// <summary>
        /// Récupère tous les scénarios disponibles sur le serveur.
        /// </summary>
        /// <returns>Une collection d'objets <see cref="Scenario"/>.</returns>
        public Task<IEnumerable<Scenario>> RecupererTousScenarios();

        /// <summary>
        /// Enregistre un scénario sur le serveur.
        /// </summary>
        /// <param name="scenario">Le scénario à enregistrer.</param>
        /// <returns>Une tâche représentant l'opération asynchrone.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de l'enregistrement du scénario.</exception>
        public Task<ApiReponse> EnregistrerScenario(Scenario scenario);

        /// <summary>
        /// Déclenche une campagne en utilisant un scénario existant et des prospects ciblés.
        /// </summary>
        /// <param name="campagneDTO">Les détails de la campagne à déclencher, incluant le scénario et les prospects.</param>
        /// <returns>Retourne <c>true</c> si la campagne a été déclenchée avec succès, <c>false</c> sinon.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors du déclenchement de la campagne.</exception>
        public Task<bool> DeclencherCampagne(CampagneDTO campagneDTO);

        /// <summary>
        /// Supprime un scénario du serveur.
        /// </summary>
        /// <param name="idScenario">int id du Scenario à supprimer</param>
        /// <returns>ApiReponse contenant le code et le message de résussite ou d'echec de l'opération</returns>
        public Task<ApiReponse> SupprimerScenario(int idScenario);

        /// <summary>
        /// Vérifie si un scénario est référencé dans Conversations
        /// </summary>
        /// <param name="idScenario">int id du Scenario à vérifier</param>
        /// <returns>ApiReponse contenant le code et le message de résussite ou d'echec de l'opération</returns>
        public Task<ApiReponse> VerifierQuestionsScenario(int idScenario);
    }

}
