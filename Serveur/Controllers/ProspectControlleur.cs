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
        /// Renvoie tous les prospects
        /// </summary>
        /// <returns>La liste de tous les prospects</returns>
        [HttpGet("RecupererTousProspects")]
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
                if (ProspectManager.Instance.SupprimerProspect(id.Value))
                {
                    response = Ok("User Deleted");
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
            ActionResult result = new BadRequestResult();
            bool isSuccess = await prospectManager.ImporterProspects(prospects);

            if (isSuccess)
            {
                result = Ok();
            }

            return result;
        }




        /// <summary>
        /// Ajout d'un invité
        /// </summary>
        /// <param name="invite">invité à ajouter</param>
        /// <returns></returns>
        [HttpPost("AjouterProspect")]
        public async Task<ActionResult> AddUser([FromBody] Prospect? prospect)
        {
            ActionResult result = BadRequest();

            if (await ProspectManager.Instance.AjouterProspect(prospect)) result = Ok(prospect);

            return result;
        }


    }
}
