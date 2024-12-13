using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Serveur.Data;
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
    public class ProspectControlleur : ControllerBase
    {
        ProspectManager prospectManager;

        /// <summary>
        /// Constructeur du controlleur
        /// </summary>
        /// <param name="prospectManager">gestionnaire de prospect</param>
        public ProspectControlleur(ProspectManager prospectManager)
        {
          this.prospectManager = prospectManager;
        }


        /// <summary>
        /// Renvoie tous les prospects
        /// </summary>
        /// <returns>La liste de tous les prospects</returns>
        [HttpGet("RecupererTousProspects")]
        public async Task<ActionResult<IEnumerable<Prospect>>> RecupererTousProspects()
        {
            IEnumerable<Prospect> prospects = await prospectManager.RecupererTousProspects();

            

            return Ok(prospects);
        }


        /// <summary>
        /// Met un prospect dans la liste noire
        /// </summary>
        /// <param name="id">id du prospect</param>
        /// <returns>Un IActionResult indiquant le résultat de l'ajout en liste noire</returns>
        [HttpGet("AjouterListeNoireProspect")]
        public async Task<IActionResult> AjouterListeNoireProspect(int? id)
        {
            IActionResult response = BadRequest("No id specified");
            ApiReponse apiReponse;
            if (id.HasValue)
            {
                response = NotFound();
                apiReponse = await prospectManager.AjouterListeNoireProspect(id.Value);
                return Ok(apiReponse);
            }
            return Ok(response);
        }

        /// <summary>
        /// Supprime une liste de prospects
        /// </summary>
        /// <param name="id">id de l'invité à supprimer</param>
        /// <returns></returns>
        [HttpPost("SupprimerProspect")]
        public async Task<IActionResult> SupprimerListProspect(List<int>? ids)
        {
            IActionResult response = BadRequest("No id specified");


            bool success = await prospectManager.SupprimerListProspects(ids);


            if (success) response = Ok();
            return response;
        }

        /// <summary>
        /// Modifie un prospect existant.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        /// <returns>Un IActionResult indiquant le résultat de la modification.</returns>
        [HttpPut("ModifierProspect")]
        public async Task<IActionResult> ModifierProspect([FromBody] Prospect prospect)
        {
            IActionResult response = BadRequest("Prospect invalide");

            if (prospect != null && prospect.idProspect > 0)
            {
                ApiReponse apiReponse = await prospectManager.ModifierProspect(prospect);
                if (apiReponse != null)
                {
                    response = Ok(apiReponse);
                }
            }

            return response;
        }

        /// <summary>
        /// Récupère les sources associées à un prospect.
        /// </summary>
        /// <param name="id">L'ID du prospect.</param>
        /// <returns>Un IActionResult contenant la liste des sources ou un message d'erreur.</returns>
        [HttpGet("RecupererSourcesDeProspect")]
        public IActionResult RecupererSourcesDeProspect(int? id)
        {
            IActionResult response = BadRequest("Pas de id specifier");
            if (id.HasValue)
            {
                response = NotFound();
                List<string> sources = prospectManager.RecupererSourcesDeProspect(id.Value).Result;
                if (sources != null)
                {
                    response = Ok(sources);
                }
            }
            return response;
        }

        /// <summary>
        /// Renvoie tous les invités
        /// </summary>
        /// <returns></returns>
        [HttpPost("ImporterProspects")]
        public async Task<ActionResult> ImporterProspectsCSV(List<Prospect> prospects)
        {
            ActionResult result;
            try
            {
                ApiReponse apiReponse = await prospectManager.ImporterProspectsCSV(prospects);

                result = Ok(apiReponse);
            }
            catch (Exception ex)
            {
                // En cas d'erreur interne
                result = StatusCode(500, $"Erreur interne : {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Ajout d'un prospect
        /// </summary>
        /// <param name="prospect">prospect à ajouter</param>
        /// <returns>Task<ActionResult> resulat de l'ajout en bdd</returns>
        [HttpPost("AjouterProspect")]
        public async Task<ActionResult> AjouterProspect([FromBody] Prospect? prospect)
        {
            ActionResult result = BadRequest();

            if (await prospectManager.AjouterProspect(prospect)) result = Ok(prospect);

            return result;
        }

        /// <summary>
        /// Supprime un prospect.
        /// </summary>
        /// <param name="id">L'ID du prospect à supprimer.</param>
        /// <returns>Un IActionResult indiquant le résultat de la suppression.</returns>
        [HttpGet("SupprimerProspect")]
        public async Task<IActionResult> SupprimerProspect(int? id)
        {
            IActionResult response = BadRequest("No id specified");
            if (id.HasValue)
            {
                response = NotFound();
                if (await prospectManager.SupprimerProspect(id.Value))
                {
                    response = Ok("Utilisateur supprime");
                }
            }
            return response;
        }

        /// <summary>
        /// Met un prospect dans la liste noire
        /// </summary>
        /// <param name="numTel">numéro de téléphone du prospect</param>
        /// <returns>Un IActionResult indiquant le résultat de sa suppression de la liste noire et sa remise en données clair, avec un message d'information</returns>
        [HttpGet("RetirerListeNoireProspect")]
        public async Task<IActionResult> RetirerListeNoireProspect(string? numTel)
        {
            IActionResult response = BadRequest("No numTel specified");
            if (!string.IsNullOrEmpty(numTel))
            {
                ApiReponse apiReponse = await prospectManager.RetirerListeNoireProspect(numTel);
                return Ok(apiReponse);
            }
            return response;
        }

        /// <summary>
        /// Récupère les sources associées à un prospect.
        /// </summary>
        /// <param name="id">L'ID du prospect.</param>
        /// <returns>Un IActionResult contenant la liste des sources ou un message d'erreur.</returns>
        [HttpGet("RecupererToutesSources")]
        public async Task<IActionResult> RecupererToutesSources()
        {
            try
            {
                ApiReponse apiReponse = await prospectManager.RécupererToutesSources();

                // Sources trouvées
                if (apiReponse.Success == 0)
                {
                    return Ok(apiReponse);
                }
                else
                {
                    switch (apiReponse.Success)
                    {
                        case 1: // Aucune source trouvée
                            return NotFound(apiReponse);
                        default:
                            return StatusCode(500, apiReponse);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex + "Erreur lors de la récupération des sources");
                return StatusCode(500, $"Erreur interne du serveur : {ex.Message}");
            }
        }

        [HttpPost("AjouterSourceProspect")]
        public async Task<ActionResult> AjouterSourceProspectExistant(Prospect prospect)
        {
            ActionResult result = BadRequest();
            if (await prospectManager.AjouterSourceProspect(prospect)) result = Ok(prospect);
            return result;
        }
    }
}
