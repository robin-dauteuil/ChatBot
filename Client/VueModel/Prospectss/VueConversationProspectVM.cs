using Client.Model.Conversationss;
using Client.Reseau;
using Client.VueModel.Conversationss;
using Microsoft.Xaml.Behaviors.Core;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Client.VueModel.Prospectss
{
    /// <summary>
    /// Vue-modèle de la page conversation prospect
    /// </summary>
    public class VueConversationProspectVM : Notificateur
    {
        private readonly ConversationDAO conversationDAO;
        private ConversationVM conversation;
        private string messageTexte;
        private ResourceDictionary styles;
        private readonly ProspectVM prospect;

        /// <summary>
        /// Message à envoyer
        /// </summary>
        public string MessageTexte { get => messageTexte; set { messageTexte = value; Notifier(); } }

        /// <summary>
        /// Commande d'envoi de message
        /// </summary>
        public ICommand Envoi_Commande { get => new ActionCommand(async () => await EnvoyerMessage()); }

        /// <summary>
        /// Dictionnaire de styles de la vue
        /// </summary>
        public ResourceDictionary Styles { get => styles; internal set => styles = value; }

        /// <summary>
        /// Crée une instance de la classe <see cref="VueConversationProspectVM"/>
        /// </summary>
        /// <param name="prospect">Prospect lié à la vue</param>
        public VueConversationProspectVM(ProspectVM prospect)
        {
            this.conversationDAO = new ConversationDAO();
            this.prospect = prospect;
        }

        /// <summary>
        /// Envoie le message à l'API
        /// </summary>
        private async Task EnvoyerMessage()
        {
            if (!string.IsNullOrWhiteSpace(MessageTexte))
            {
                //await conversationDAO.InsererMessageChatBot(MessageTexte, conversation.model);
            }
        }

        /// <summary>
        /// Génère les controles de la conversation et les ajoute à la vue
        /// </summary>
        /// <param name="parent">Panel d'affichage de la conversation</param>
        private void GenererMessages(Panel parent)
        {
            if (conversation.messages.Count() == 0)
            {
                TextBlock textBlock = new TextBlock
                {
                    Text = "Aucun message",

                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 40
                };

                parent.Children.Add(textBlock);
            }
            else
            {
                foreach (var message in conversation.messages)
                {
                    Border border = new Border();
                    StackPanel panel = new StackPanel();
                    TextBlock messageTextBlock = new TextBlock();
                    TextBlock dateTextBlock = new TextBlock();


                    messageTextBlock.Text = message.Texte ?? "";
                    dateTextBlock.Text = message.DateFormatee;
                    dateTextBlock.Style = message.EstRecu ? (Style)Styles["ReceivedMessageDate"] : (Style)Styles["SentMessageDate"];
                    border.Style = message.EstRecu ? (Style)Styles["ReceivedMessage"] : (Style)Styles["SentMessage"];
                    border.Child = messageTextBlock;
                    panel.Children.Add(border);
                    panel.Children.Add(dateTextBlock);

                    parent.Children.Add(panel);
                }
            }
            
        }

        /// <summary>
        /// Charge la conversation du prospect
        /// </summary>
        /// <param name="idProspect">id du prospect</param>
        /// <param name="parent">panel d'affichage de la conversation</param>
        /// <returns>Une VM de la conversation</returns>
        public async Task ChargerConversation(int idProspect, Panel parent)
        {
            this.conversation = new ConversationVM(await conversationDAO.RecupererConversationProspectEnCours(idProspect));
            GenererMessages(parent);
        }
    }
}
