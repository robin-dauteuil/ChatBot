using Microsoft.AspNetCore.Mvc;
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
    }
}
