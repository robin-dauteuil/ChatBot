using Client.Reseau;
using Client.Reseau.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
    public interface IScenarioDAO
    {
        public Task<IEnumerable<Scenario>> RecupererTousScenarios();

        /// <summary>
        /// Enregistre un scénario sur le serveur.
        /// </summary>
        /// <param name="scenario">Le scénario à ajouter.</param>
        /// <returns>Retourne true si l'enregistrement est réussi, false sinon.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de l'enregistrement du scénario.</exception>
        public Task<ApiReponse> EnregistrerScenario(Scenario scenario);

        public Task<bool> DeclencherCampagne(CampagneDTO campagneDTO);

        /// <summary>
        /// Supprime un scénario du serveur.
        /// </summary>
        /// <param name="idScenario"></param>
        /// <returns></returns>
        public Task<ApiReponse> SupprimerScenario(int idScenario);

        /// <summary>
        /// Vérifie si un scénario est référencé dans Conversations
        /// </summary>
        /// <param name="idScenario"></param>
        /// <returns></returns>
        public Task<ApiReponse> VerifierQuestionsScenario(int idScenario);
    }
}
