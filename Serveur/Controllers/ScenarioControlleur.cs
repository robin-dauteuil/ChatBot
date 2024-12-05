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

        public ScenarioControlleur()
        {
            scenarioManager = ScenarioManager.Instance;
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
                reponse = StatusCode(500, "Une erreur est survenue lors de l'enregistrement.");
                if (await scenarioManager.EnregistrerScenario(scenario))
                {
                    reponse = Ok("Scénario enregistré");
                }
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
    }
}
