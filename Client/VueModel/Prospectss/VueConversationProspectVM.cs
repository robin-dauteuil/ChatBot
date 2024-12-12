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
    /// VueModèle de la vue de la conversation avec un prospect
    /// </summary>
    public class VueConversationProspectVM 
    {
        private readonly ConversationDAO conversationDAO;
        private ConversationVM conversation;
        private readonly ProspectVM prospect;
        private string messageTexte;
        private ResourceDictionary styles;


        /// <summary>
        /// Texte du message à envoyer
        /// </summary>
        public string MessageTexte 
        {
            get => messageTexte;
            set =>messageTexte = value;
        }

       
        /// <summary>
        /// Styles de la conversation
        /// </summary>
        public ResourceDictionary Styles 
        {
            get => styles;
            set => styles = value;
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="VueConversationProspectVM"/>
        /// </summary>
        /// <param name="prospect">ProspectVM</param>
        public VueConversationProspectVM(ProspectVM prospect)
        {
            this.conversationDAO = new ConversationDAO();
            this.prospect = prospect;
        }

        

        /// <summary>
        /// Génère les controles de la conversation et les ajoute à la vue
        /// </summary>
        /// <param name="parent">Panel d'affichage de la conversation</param>
        private void GenererMessages(Panel parent)
        {
            if (conversation.messages.Count() == 0)
            {
                TextBlock textBlock = new TextBlock();
                textBlock.Text = Ressources.Strings.aucunMessage;

                textBlock.HorizontalAlignment = HorizontalAlignment.Center;
                textBlock.VerticalAlignment = VerticalAlignment.Center;
                textBlock.FontSize = 40;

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
