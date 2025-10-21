using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Serveur.ChatBotProj;
using Serveur.Model;
using Serveur.Model.Prospects;
using System.ComponentModel;
using Serveur.Data;
using Serveur.Model.Scenarios;

namespace Serveur.Controllers
{

    /// <summary>
    /// Permet d'envoyer des réponses http au client
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class ChatBotController : ControllerBase
    {

        private ChatBotManager _chatBotManager;

        /// <summary>
        /// Constructeur de la classe ChatBotController
        /// </summary>
        /// <param name="chatBotManager">gestionnaire du chatbot</param>
        public ChatBotController(ChatBotManager chatBotManager)
        {
            _chatBotManager = chatBotManager;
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
                var scenarios = await _chatBotManager.RecupererTousScenarios();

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
        /// Récupère tous les scénarios disponibles
        /// </summary>
        /// <returns>Une liste de tous les scénarios ou un message d'erreur si aucun n'est trouvé</returns>
        [HttpGet("RepondreCampagne")]
        public async Task<IActionResult> RepondreCampagne(int idProspect, int option)
        {
            IActionResult result;

            try { 
                // Appel de la méthode pour récupérer tous les scénarios
                _chatBotManager.RepondreCampagne(idProspect, option);
                result = Ok();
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

            try
            {
                // Accéder aux objets désérialisés
                Scenario scenario = campagneDto.Scenario;
                List<Prospect> prospects = campagneDto.Prospects;
                string nomCampagne = campagneDto.NomCampagne;

                // Traiter la campagne ici
                _chatBotManager.DeclencherCampagne(scenario, prospects, nomCampagne);

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500,ex.Message);
            }
        }




    }
}
