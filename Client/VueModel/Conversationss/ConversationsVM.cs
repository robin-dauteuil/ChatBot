using Client.Model.Conversationss;
using Client.Model.Prospectss;
using Client.Reseau;
using Client.VueModel.Prospectss;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Client.VueModel.Conversationss
{
    public class ConversationsVM : Notificateur
    {

        private IConversationDAO conversationDAO = new ConversationDAO();
        private Conversations model;

        private ObservableCollection<ConversationVM> listeConversations = new ObservableCollection<ConversationVM>();

        public IEnumerable<ConversationVM> ListeConversations
        {
            get
            {
                return listeConversations;
            }
        }


        public ConversationsVM()
        {
            this.model = new Conversations();
            Initialize();
        }

        public ConversationsVM(Conversations model)
        {
            this.model = model;
            Initialize();
        }

        /// <summary>
        /// Initialise la liste des conversations et configure les gestionnaires d'événements.
        /// </summary>
        private void Initialize()
        {
            listeConversations = new ObservableCollection<ConversationVM>();
            foreach (Conversation conversation in model.listConversations)
            {
                listeConversations.Add(new ConversationVM(conversation));
            }
            this.model.PropertyChanged += Model_PropertyChanged;
        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(model.listConversations))
            {
                UpdateListeConversations();
            }
        }

        private void UpdateListeConversations()
        {
            listeConversations.Clear();
            foreach (Conversation conversation in model.listConversations)
            {
                listeConversations.Add(new ConversationVM(conversation));
            }
            Notifier(nameof(listeConversations));
        }



        public async Task<List<ProspectVM>> RecupererProspectsAvecConversationEnCours(ProspectsVM prospectsVM)
        {
            List<ProspectVM> listeProspectVM = prospectsVM.ListeProspectsSelectionnes();
            List<Prospect> prospects = prospectsVM.ConvertirListeEnProspects(listeProspectVM);
            
            List<Prospect> convEncours = await conversationDAO.RecupererProspectsAvecConversationEnCours(prospects);
            List<ProspectVM> convEnCoursVm = new List<ProspectVM>();
            foreach (Prospect prospect in convEncours)
            {
                convEnCoursVm.Add(new ProspectVM(prospect));
            }

            return convEnCoursVm;
        }
    }
}
