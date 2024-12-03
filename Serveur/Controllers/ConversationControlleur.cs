using Microsoft.AspNetCore.Mvc;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;

namespace Serveur.Controllers
{

    /// <summary>
    /// Permet d'envoyer des réponses http au client
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class ConversationControlleur : ControllerBase
    {


        /// <summary>
        /// Supprime une liste de prospects
        /// </summary>
        /// <param name="id">id de l'invité à supprimer</param>
        /// <returns></returns>
        [HttpPost("RecupererProspectsAvecConversationEnCours")]
        public async Task<IActionResult> RecupererProspectsAvecConversationEnCours(List<Prospect> prospects)
        {
            

            List<Prospect> prospectsAvecConversation = await ConversationManager.Instance.RecupererProspectsAvecConversationEnCours(prospects);

            return Ok(prospectsAvecConversation);   



        }



    }
}
