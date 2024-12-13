using Client.Model.Conversationss;
using Client.Model.Prospectss;
using Client.Reseau;
using Client.VueModel.Conversationss;
using Microsoft.Xaml.Behaviors.Core;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Client.VueModel.Prospectss
{
    /// <summary>
    /// Vue-modèle de la page profil prospect
    /// </summary>
    public class VueProfilProspectVM : Notificateur
    {
        private readonly ProspectVM prospect;
        private readonly IConversationDAO conversationDAO;
        private readonly Dictionary<string,ConversationVM> conversations;
        private string nomComplet;
        private string sourcesFormatees;
        private string mail;
        private string telephoneFormate;
        private string adresse;
        private Brush statutContrasteBrush;
        private Brush statutBrush;
        private string dateImportMessage;
        private string statutMessage;
        private string dernierEnvoi;
        private string dernierRecu;

        /// <summary>
        /// Nom complet du prospect
        /// </summary>
        public string NomComplet { get => nomComplet; }

        /// <summary>
        /// Sources du prospect
        /// </summary>
        public string SourcesFormatees { get => sourcesFormatees; }

        /// <summary>
        /// mail du prospect
        /// </summary>
        public string Mail { get => mail; }

        /// <summary>
        /// Telephone du prospect
        /// </summary>
        public string TelephoneFormate { get => telephoneFormate; }

        /// <summary>
        /// Adresse du prospect
        /// </summary>
        public string Adresse { get => adresse; }

        /// <summary>
        /// Couleur de contraste du panneau de statut
        /// </summary>
        public Brush StatutContrasteBrush { get => statutContrasteBrush; }

        /// <summary>
        /// Couleur de fond du panneau de statut
        /// </summary>
        public Brush StatutBrush { get => statutBrush; }

        /// <summary>
        /// Message de la date d'import
        /// </summary>
        public string DateImportMessage { get => dateImportMessage; }

        /// <summary>
        /// Message du panneau de statut
        /// </summary>
        public string StatutMessage { get => statutMessage; }

        /// <summary>
        /// Date du dernier message envoyé
        /// </summary>
        public string DernierEnvoi { get => dernierEnvoi; private set { dernierEnvoi = value; Notifier(); } }

        /// <summary>
        /// Date du dernier message reçu
        /// </summary>
        public string DernierRecu { get => dernierRecu; private set { dernierRecu = value; Notifier(); } }

        /// <summary>
        /// Crée une instance de la classe ProfilProspectVM
        /// </summary>
        /// <param name="prospect"> prospect </param>
        public VueProfilProspectVM(ProspectVM prospect)
        {
            this.prospect = prospect;
            conversationDAO = new ConversationDAO();
            conversations = new Dictionary<string, ConversationVM>();

            SetProperties();
        }

        private void SetProperties()
        {
            SetStatut();
            SetInfosProspect();
        }

        private void SetInfosProspect()
        {
            nomComplet = prospect.nomComplet;

            sourcesFormatees = prospect.sourcesFormatees;

            mail = prospect.mail;

            telephoneFormate = prospect.telephoneFormate;

            adresse = prospect.adresse +
                (string.IsNullOrWhiteSpace(prospect.codePostal) || string.IsNullOrWhiteSpace(prospect.adresse) ? "" : ", ") +
                prospect.codePostal;

            dateImportMessage = "Importé le "
                + prospect.dateImport?.ToString("dd/MM/yyyy", CultureInfo.InstalledUICulture)
                + " à "
                + prospect.dateImport?.ToString("t", CultureInfo.InstalledUICulture);

            dernierEnvoi = "-";
            dernierRecu = "-";
        }

        private void SetStatut()
        {
            switch (prospect.statut)
            {
                case Statut.EN_COURS:
                    statutMessage = "En cours";
                    statutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#FEF8EA");
                    statutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#A66300");
                    break;

                case Statut.ACCEPTE:
                    statutMessage = "Accepté";
                    statutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#DFFFE0");
                    statutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#338206");
                    break;

                case Statut.REFUSE:
                    statutMessage = "Refusé";
                    statutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#FFE5E5");
                    statutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#CF2407");
                    break;

                case Statut.NON_CONTACTE:
                default:
                    statutMessage = "Non contacté";
                    statutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#d8d8d8");
                    statutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#4A4A4A");
                    break;
            }
        }

        /// <summary>
        /// Charge les conversations du prospect, s'il en a
        /// </summary>
        /// <param name="panelCampagne">Panel des campagnes</param>
        /// <param name="panelConversation">Panel des conversations</param>
        internal async Task ChargerConversations(Panel panelCampagne, Panel panelConversation)
        {
            if(prospect.statut != Statut.NON_CONTACTE)
            {
                List<Conversation> conversations = await conversationDAO.RecupererToutesConversationsProspect(prospect.idProspect);
                foreach (Conversation conversation in conversations)
                    this.conversations[conversation.campagne.nom] = new ConversationVM(conversation);

                //Màj des dates de dernier envoi et réception
                List<ConversationVM> conversationVMs = this.conversations.Values.ToList();
                ConversationVM derniereConversation = conversationVMs.OrderByDescending(c => c.dateDernierMessage).First();
                List<MessageVM> receptions = derniereConversation.messages.Where(m => m.EstRecu == true).ToList();
                List<MessageVM> envois = derniereConversation.messages.Where(m => m.EstRecu == false).ToList();

                MessageVM? dernierEnvoi = receptions.OrderByDescending(m => m.Date).FirstOrDefault();
                MessageVM? dernierRecu = envois.OrderByDescending(m => m.Date).FirstOrDefault();

                DernierEnvoi = dernierEnvoi == null ? "-" : dernierEnvoi.DateFormatee;
                DernierRecu = dernierRecu == null ? "-" : dernierRecu.DateFormatee;

                RemplirPanelCampagnes(panelCampagne, panelConversation);
                RemplirPanelConversation(panelConversation, derniereConversation);
            }
            else
            {
                TextBlock textBlock = new TextBlock();
                textBlock.Text = "Ce prospect n'a pas encore été contacté.";
                textBlock.TextWrapping = TextWrapping.WrapWithOverflow;
                textBlock.FontSize = 20;
                textBlock.FontWeight = FontWeights.DemiBold;
                textBlock.HorizontalAlignment = HorizontalAlignment.Center;
                panelConversation.Children.Add(textBlock);
            }
        }

        private void RemplirPanelCampagnes(Panel panelCampagne, Panel panelConversation)
        {
            foreach(var conversation in conversations)
            {
                Button button = new Button();
                button.Margin = new Thickness(0, 0, 5, 0);
                button.Content = conversation.Key;
                button.Click += (sender, e) => RemplirPanelConversation(panelConversation, conversation.Value);
                panelCampagne.Children.Add(button);
            }
        }

        private void RemplirPanelConversation(Panel panelConversation, ConversationVM conversation)
        {
            panelConversation.Children.Clear();

            foreach (var message in conversation.messages)
            {
                TextBlock textBlock = new TextBlock();
                textBlock.Text = message.Texte;
                textBlock.Margin = new Thickness(0, 5, 0, 0);
                textBlock.HorizontalAlignment = message.EstRecu ? HorizontalAlignment.Left : HorizontalAlignment.Right;
                textBlock.Foreground = message.EstRecu ? Brushes.Gray : Brushes.DodgerBlue;
                textBlock.TextWrapping = TextWrapping.WrapWithOverflow;
                textBlock.MaxWidth = 150;

                panelConversation.Children.Add(textBlock);
            }
        }
    }
}
