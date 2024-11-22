using Microsoft.Xaml.Behaviors.Core;
using System.Windows.Input;

namespace Client.VueModel
{
    public class ConversationVM
    {
        public String MessageTexte { get; set; }

        public ICommand Envoi_Commande { get => new ActionCommand(() => EnvoyerMessage()); }

        /// <summary>
        /// Vue-Modèle lié à la
        /// </summary>
        public ConversationVM()
        {

        }

        /// <summary>
        /// Envoie le message à l'API
        /// </summary>
        private void EnvoyerMessage()
        {
            if (!String.IsNullOrWhiteSpace(MessageTexte))
            {
                //wip
            }
        }

    }
}
