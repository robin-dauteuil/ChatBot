using Client.Model.Conversationss;
using Client.Reseau;
using Client.VueModel.Conversationss;
using Microsoft.Xaml.Behaviors.Core;
using System.Windows.Input;

namespace Client.VueModel.Prospectss
{
    public class VueConversationProspectVM : Notificateur
    {
        private readonly ConversationDAO conversationDAO;
        private ConversationVM conversation;
        private readonly ProspectVM prospect;

        public string MessageTexte { get; set; }

        public ICommand Envoi_Commande { get => new ActionCommand(() => EnvoyerMessage()); }

        public VueConversationProspectVM(ProspectVM prospect)
        {
            this.conversationDAO = new ConversationDAO();
            this.prospect = prospect;
            ChargerConversation(prospect.idProspect);
            GenererMessages();
            this.prospect = prospect;
        }

        /// <summary>
        /// Envoie le message à l'API
        /// </summary>
        private void EnvoyerMessage()
        {
            if (!string.IsNullOrWhiteSpace(MessageTexte))
            {
                conversationDAO.InsererMessageChatBot(MessageTexte, conversation.model);
            }
        }

        /// <summary>
        /// Génère les controles de la conversation et les ajoute à la vue
        /// </summary>
        private void GenererMessages()
        {

        }

        /// <summary>
        /// Charge la conversation du prospect
        /// </summary>
        /// <param name="idProspect">id du prospect</param>
        /// <returns>Une VM de la conversation</returns>
        private async Task ChargerConversation(int idProspect)
        {
            this.conversation = new ConversationVM(await conversationDAO.RecupererConversationProspect(idProspect));
        }
    }
}
