using Client.VueModel.Prospectss;
using HandyControl.Controls;
using System.Windows;
using System.Windows.Controls;

namespace Client.Vue.Prospectss
{
    /// <summary>
    /// Logique d'interaction pour VueConversationProspect.xaml
    /// </summary>
    public partial class VueConversationProspect : UserControl
    {
        public VueConversationProspect(ProspectVM prospectVM)
        {
            InitializeComponent();
            VueConversationProspectVM vm = new VueConversationProspectVM(prospectVM);
            ResourceDictionary styles = this.Resources;
            vm.Styles = styles;
            this.Loaded += async (sender, e) => 
                await vm.ChargerConversation(prospectVM.idProspect, this.ConversationPanel);
            DataContext = vm;
            scrollviewerConversation.ScrollToBottom();
        }
    }
}
