using ChatBotProj;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Model;
using Serveur.ChatBotProj;
using Serveur.ChatBotProj.Data;
using Serveur.Model;
using Serveur.ChatBotProj;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Serveur.ChatBotProj;
using Serveur.Model;
using Serveur.Model.Prospects;
using System.ComponentModel;

namespace Serveur.Controllers
{

    /// <summary>
    /// Permet d'envoyer des réponses http au client
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class ChatBotController : ControllerBase
    {

        private ChatBotManager ChatBotManager = ChatBotManager.Instance;






        /// <summary>
        /// Récupère un scénario spécifique par ID
        /// </summary>
        /// <param name="id">L'ID du scénario à récupérer</param>
        /// <returns>Le scénario correspondant ou une erreur si non trouvé</returns>
        [HttpGet("RecupererScenario/{id}")]
        public async Task<ActionResult<Scenario>> RecupererScenario(int id)
        {
            // Appel de la méthode pour récupérer le scénario par ID
            var scenario = await ChatBotManager.RecupererScenario(id);

            // Vérification si le scénario existe
            if (scenario != null)
            {
                // Retourne le scénario avec le statut 200 OK
                return Ok(scenario);
            }

            // Si le scénario n'a pas été trouvé, renvoie un statut 404 Not Found
            return NotFound($"Scénario avec l'ID {id} non trouvé.");
        }

        /// <summary>
        /// Récupère tous les scénarios disponibles
        /// </summary>
        /// <returns>Une liste de tous les scénarios ou un message d'erreur si aucun n'est trouvé</returns>
        [HttpGet("RecupererTousScenarios")]
        public async Task<IActionResult> RecupererTousScenarios()
        {
            IActionResult result;

            try
            {
                // Appel de la méthode pour récupérer tous les scénarios
                var scenarios = await ChatBotManager.RecupererTousScenarios();

                // Vérifie si des scénarios sont trouvés
                result = (scenarios != null && scenarios.Any())
                    ? Ok(scenarios)
                    : NoContent();
            }
            catch (Exception ex)
            {
                // Gestion des exceptions
                result = StatusCode(500, $"Erreur lors de la récupération des scénarios : {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Déclenche une campagne en utilisant un scénario et une liste de prospects.
        /// </summary>
        /// <param name="scenario">Le scénario utilisé pour la campagne.</param>
        /// <param name="prospects">La liste des prospects ciblés par la campagne.</param>
        /// <returns>Un statut HTTP indiquant le succès ou l'échec de l'opération.</returns>
        [HttpPost("DeclencherCampagne")]
        public async Task<IActionResult> DeclencherCampagne([FromBody] CampagneDTO campagneDto)
        {
            if (campagneDto == null || campagneDto.Scenario == null || campagneDto.Prospects == null)
            {
                return BadRequest("Les données de la campagne sont incomplètes ou invalides.");
            }

            try
            {
                // Accéder aux objets désérialisés
                Scenario scenario = campagneDto.Scenario;
                List<Prospect> prospects = campagneDto.Prospects;
                string nomCampagne = campagneDto.NomCampagne;

                // Traiter la campagne ici
                ChatBotManager.Instance.DeclencherCampagne(scenario, prospects, nomCampagne);

                return Ok("Campagne déclenchée avec succès.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors du déclenchement de la campagne : {ex.Message}");
            }
        }




    }
}
