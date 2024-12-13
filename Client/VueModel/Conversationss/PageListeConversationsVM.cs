using Client.Vue.Prospectss;
using Client.VueModel.Prospectss;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace Client.VueModel.Conversationss
{
    /// <summary>
    /// VueModèle de la page de liste des conversations
    /// </summary>
    public class PageListeConversationsVM : Notificateur
    {
        private ProspectsVM _prospectsVM;
        private ProspectVM _prospectVMSelectionne;

        /// <summary>
        /// Prospect sélectionné
        /// </summary>
        public ProspectVM prospectVMSelectionne
        {
            get => _prospectVMSelectionne;
            set
            {
                _prospectVMSelectionne = value;
                Notifier();
            }
        }

        /// <summary>
        /// Liste des prospects
        /// </summary>
        public ObservableCollection<ProspectVM> prospectsVM
        {
            get => new ObservableCollection<ProspectVM>(_prospectsVM.listeProspects);
        }

        /// <summary>
        /// Crée une nouvelle instance de <see cref="PageListeConversationsVM">
        /// </summary>
        /// <param name="prospectsVM">liste des prospects</param>
        public PageListeConversationsVM(ProspectsVM prospectsVM)
        {
            this._prospectsVM = prospectsVM;
        }

        /// <summary>
        /// permet d'ouvrir la conversation du prospect selectionne
        /// </summary>
        /// <param name="frame">frame d'affichage pour la conversation</param>
        /// <param name="prospectVM">Prospect sélectionné</param>
        public void ProspectSelectionne(Frame frame,ProspectVM prospectVM)
        {
            ///rajouter la logique pour ouvrir le frame de la conversation du selectedProspect
            frame.Navigate(new VueConversationProspect(prospectVM));
            prospectVM.EstSelectionne = true;
            prospectVMSelectionne = prospectVM;
        }

    }
}
