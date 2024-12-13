using Microsoft.AspNetCore.Mvc;
using Serveur.Model.Conversations;
using Serveur.Model.Scenarios;
using Serveur.Model.Prospects;
using Serveur.Data;

namespace Serveur.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ConversationControlleur : ControllerBase
    {
        private readonly ConversationManager _manager;

        /// <summary>
        /// Crée une nouvelle instance du ConversationControlleur.
        /// </summary>
        public ConversationControlleur(ConversationManager manager)
        {
            _manager = manager;
        }

        /// <summary>
        /// Récupère la conversation en cours pour un prospect donné.
        /// </summary>
        /// <param name="idProspect">L'ID du prospect pour lequel récupérer la conversation.</param>
        /// <returns>Une instance de Conversation ou un message d'erreur.</returns>
        [HttpGet("RecupererConversationProspectEnCours")]
        public async Task<IActionResult> RecupererConversationProspectEnCours(int idProspect)
        {
            ApiReponse apiReponse;
            try
            {
                apiReponse = await _manager.RecupererConversationProspectEnCours(idProspect);
                return Ok(apiReponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }

        /// <summary>
        /// Met à jour la question actuelle d'une conversation donnée.
        /// </summary>
        /// <param name="payload">anonyme contenant la conversation et la question</param>
        /// <returns>Un booléen indiquant si la mise à jour a réussi.</returns>
        [HttpPut("mettreAJourQuestionActuelle")]
        public async Task<ActionResult<bool>> MettreAJourQuestionActuelle([FromBody] dynamic payload)
        {
            ActionResult<bool> action;
            try
            {
                Conversation conversation = payload.conversation.ToObject<Conversation>();
                Question question = payload.question.ToObject<Question>();
                var result = await _manager.MettreAJourQuestionActuelle(conversation, question);

                if (result)
                    action = Ok("Question actuelle mise à jour avec succès.");
                else
                    action = BadRequest("Échec de la mise à jour de la question actuelle.");

                return action;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }

        /// <summary>
        /// Insère un message envoyé par un prospect dans une conversation.
        /// </summary>
        /// <param name="contenuMessage">Contenu du message du prospect.</param>
        /// <param name="conversation">Conversation associée au message.</param>
        /// <returns>True si l'insertion a réussi.</returns>
        [HttpPost("insererMessageProspect")]
        public async Task<ActionResult<bool>> InsererMessageProspect(string contenuMessage, [FromBody] Conversation conversation)
        {
            ActionResult<bool> action;
            try
            {
                var result = await _manager.InsererMessageProspect(contenuMessage, conversation);

                if (result)
                    action = Ok("Message du prospect inséré avec succès.");
                else
                    action = BadRequest("Échec de l'insertion du message du prospect.");

                return action;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }

        /// <summary>
        /// Insère un message envoyé par le chatbot dans une conversation.
        /// </summary>
        /// <param name="contenuMessage">Contenu du message du chatbot.</param>
        /// <param name="conversation">Conversation associée au message.</param>
        /// <returns>True si l'insertion a réussi.</returns>
        [HttpPost("insererMessageChatbot")]
        public async Task<ActionResult<bool>> InsererMessageChatBot(string contenuMessage, [FromBody] Conversation conversation)
        {
            ActionResult<bool> action;
            try
            {
                var result = await _manager.InsererMessageChatBot(contenuMessage, conversation);

                if (result)
                    action = Ok("Message du chatbot inséré avec succès.");
                else
                    action = BadRequest("Échec de l'insertion du message du chatbot.");

                return action;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }

        /// <summary>
        /// Cherche parmi une liste de prospects ceux qui ont une conversation en cours
        /// </summary>
        /// <param name="prospects">liste des prospects à traiter</param>
        /// <returns>liste des prospects avec une conversation en cours</returns>
        [HttpPost("RecupererProspectsAvecConversationEnCours")]
        public async Task<IActionResult> RecupererProspectsAvecConversationEnCours(List<Prospect> prospects)
        {
            List<Prospect> prospectsAvecConversation = await _manager.RecupererProspectsAvecConversationEnCours(prospects);

            return Ok(prospectsAvecConversation);
        }

        /// <summary>
        /// renvoie la liste des conversations du prospect, s'il en a
        /// </summary>
        /// <param name="idProspect">id du prospect</param>
        /// <returns>liste des conversations du prospect s'il en a</returns>
        [HttpGet("recupererToutesConversationsProspect")]
        public async Task<IActionResult> RecupererToutesConversationsProspect(int idProspect)
        {
            try
            {
                ApiReponse<List<Conversation>> apiReponse = await _manager.RecupererToutesConversationsProspect(idProspect);

                return Ok(apiReponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }
    }
}
