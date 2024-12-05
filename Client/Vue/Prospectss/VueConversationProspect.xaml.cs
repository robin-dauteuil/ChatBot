using Client.VueModel.Prospectss;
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
            DataContext = new VueConversationProspectVM(prospectVM);
        }
    }
}
