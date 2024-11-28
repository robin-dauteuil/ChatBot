using Microsoft.Xaml.Behaviors.Core;
using System.Windows.Input;

namespace Client.VueModel.Prospectss
{
    public class VueConversationProspectVM : Notificateur
    {
        public string MessageTexte { get; set; }

        public ICommand Envoi_Commande { get => new ActionCommand(() => EnvoyerMessage()); }

        /// <summary>
        /// Envoie le message à l'API
        /// </summary>
        private void EnvoyerMessage()
        {
            if (!string.IsNullOrWhiteSpace(MessageTexte))
            {
                //wip
            }
        }
    }
}
