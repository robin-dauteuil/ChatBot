using Client.VueModel;
using System.Windows.Controls;

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour ProfilProspect.xaml
    /// </summary>
    public partial class ProfilProspect : Page
    {
        public ProfilProspect(Frame parent, ProspectVM prospect)
        {
            DataContext = new ProfilProspectVM(parent, prospect);

            InitializeComponent();
        }

        private void EditButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            //navigation vers page d'edit
        }
    }
}
