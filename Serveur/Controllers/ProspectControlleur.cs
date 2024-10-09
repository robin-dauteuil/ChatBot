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

        [HttpGet("ModifierProspect")]
        public IActionResult ModifierProspect(int? id, string nom, string prenom, string telephone, string dateImport, bool estBloque, int idStatus)
        {
            IActionResult response = BadRequest("Pas de id specifier");
            if (id.HasValue)
            {
                response = NotFound();
                Prospect prospect = new Prospect(id.Value, nom, prenom, telephone, System.DateTime.Parse(dateImport), estBloque, (Statut)idStatus);
                if (ProspectManager.Instance.ModifierProspect(prospect).Result)
                {
                    response = Ok("Utilisateur Modifier");
                }
            }
            return response;
        }


    }
}
