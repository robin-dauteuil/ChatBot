using Microsoft.AspNetCore.Mvc;
using Serveur.Data;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;

namespace Serveur.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ScenarioControlleur : ControllerBase
    {
        ScenarioManager scenarioManager;

        /// <summary>
        /// Constructeur de la classe ScenarioControlleur
        /// </summary>
        /// <param name="scenarioManager">gestionnaire de Scenario</param>
        public ScenarioControlleur(ScenarioManager scenarioManager)
        {
            this.scenarioManager = scenarioManager;
        }

        /// <summary>
        /// Enregistre un scénario
        /// </summary>
        /// <param name="scenario"></param>
        /// <returns></returns>
        [HttpPost("EnregistrerScenario")]
        public async Task<IActionResult> EnregistrerScenario(Scenario scenario)
        {
            IActionResult reponse = BadRequest("Pas de scénario renseigné");

            if (scenario != null)
            {
                ApiReponse apiReponse = await scenarioManager.EnregistrerScenario(scenario);
                reponse = Ok(apiReponse);
            }

            return reponse;
        }

        /// <summary>
        /// Récupère tous les scénarios
        /// </summary>
        /// <returns></returns>
        [HttpGet("RecupererTousScenarios")]
        public async Task<ActionResult<IEnumerable<string>>> RecupererTousScenarios()
        {
            ActionResult<IEnumerable<string>> result = new BadRequestResult();
            IEnumerable<Scenario> scenarios = await scenarioManager.RecupererTousScenarios();

            if (scenarios != null)
            {
                result = Ok(scenarios);
            }

            return result;
        }

        /// <summary>
        /// Supprime un scénario
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("SupprimerScenario")]
        public async Task<IActionResult> SupprimerScenario(int? id)
        {
            IActionResult reponse = BadRequest("Pas d'id renseigné");

            if (id.HasValue)
            {
                ApiReponse apiReponse = await scenarioManager.SupprimerScenario(id.Value);
                reponse = Ok(apiReponse);
            }

            return reponse;
        }

        /// <summary>
        /// Vérifie si un scénario est référencé dans Conversations
        /// </summary>
        /// <param name="id">id du scénario</param>
        /// <returns>Vrai s'il n'y a pas de référence dans Conversations</returns>
        [HttpGet("VerifierQuestionsScenario")]
        public async Task<IActionResult> VerifierQuestionsScenario(int? id)
        {
            IActionResult reponse = BadRequest("Pas d'id renseigné");

            if (id.HasValue)
            {
                ApiReponse apiReponse = await scenarioManager.VerifierQuestionsScenario(id.Value);
                reponse = Ok(apiReponse);
            }

            return reponse;
        }
    }
}
