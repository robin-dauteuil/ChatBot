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


    }
}
