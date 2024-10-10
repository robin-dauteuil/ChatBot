using Microsoft.AspNetCore.Mvc;
using Model;
using Serveur.Model;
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
        /// Renvoie tous les invités
        /// </summary>
        /// <returns></returns>
        [HttpGet("RecuperProspects")]
        public ActionResult<IEnumerable<string>> RecupererTousProspects()
        {
            ActionResult<IEnumerable<string>> result = new BadRequestResult();
            IEnumerable<Prospect> prospects = prospectManager.RecupererTousProspects();

            if (prospects != null)
            {
                result = Ok(prospects);
            }

            return result;
        }


        /// <summary>
        /// Supprime un invité
        /// </summary>
        /// <param name="id">id de l'invité à supprimer</param>
        /// <returns></returns>
        [HttpGet("SupprimerProspect")]
        public IActionResult SupprimerProspect(int? id)
        {
            IActionResult response = BadRequest("No id specified");
            if (id.HasValue)
            {
                response = NotFound();
                if (ProspectManager.Instance.DeleteProspect(id.Value))
                {
                    response = Ok("User Deleted");
                }
            }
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


    }
}
