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


        public ProspectControlleur()
        {
            prospectManager = ProspectManager.Instance;
        }


        /// <summary>
        /// Renvoie tous les prospects
        /// </summary>
        /// <returns>La liste de tous les prospects</returns>
        [HttpGet("RecupererTousProspects")]
        public async Task<ActionResult<IEnumerable<string>>> RecupererTousProspects()
        {
            ActionResult<IEnumerable<string>> result = new BadRequestResult();
            IEnumerable<Prospect> prospects = await prospectManager.RecupererTousProspects();

            if (prospects != null)
            {
                result = Ok(prospects);
            }

            return result;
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
                apiReponse = await ProspectManager.Instance.AjouterListeNoireProspect(id.Value);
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


            bool success = await ProspectManager.Instance.SupprimerListProspects(ids);


            if (success) response = Ok();
            return response;
        }

        /// <summary>
        /// Modifie un prospect existant.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        /// <returns>Un IActionResult indiquant le résultat de la modification.</returns>
        [HttpPut("ModifierProspect")]
        public IActionResult ModifierProspect([FromBody] Prospect prospect)
        {
            IActionResult response = BadRequest("Prospect invalide");

            if (prospect != null && prospect.idProspect > 0)
            {

                if (ProspectManager.Instance.ModifierProspect(prospect).Result)
                {
                    response = Ok("Utilisateur Modifié");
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
                List<string> sources = ProspectManager.Instance.RecupererSourcesDeProspect(id.Value).Result;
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
        public async Task<ActionResult> ImporterProspect(List<Prospect> prospects)
        {
            ActionResult result;
            try
            {
                bool isSuccess = await prospectManager.ImporterProspects(prospects);

                if (isSuccess)
                {
                    result = Ok("Tous les prospects ont été importés avec succès.");
                }
                else
                {
                    // Succès partiel ou échec
                    result = StatusCode(206, "Certains prospects n'ont pas pu être importés.");
                }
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

            if (await ProspectManager.Instance.AjouterProspect(prospect)) result = Ok(prospect);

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
                if (await ProspectManager.Instance.SupprimerProspect(id.Value))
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
                ApiReponse apiReponse = await ProspectManager.Instance.RetirerListeNoireProspect(numTel);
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
        public IActionResult RecupererToutesSources()
        {
            IActionResult response = NotFound();

            List<string> sources = ProspectManager.Instance.RécupererToutesSources().Result;
            if (sources != null)
            {
                response = Ok(sources);
            }

            return response;
        }

        [HttpPost("AjouterSourceProspect")]
        public async Task<ActionResult> AjouterSourceProspectExistant(Prospect prospect)
        {
            ActionResult result = BadRequest();
            if (await ProspectManager.Instance.AjouterSourceProspect(prospect)) result = Ok(prospect);
            return result;
        }
    }
}
