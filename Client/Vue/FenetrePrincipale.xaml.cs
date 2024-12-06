using Client.Model;
using Client.Model.Prospectss;
using Client.Model.Scenarioss;
using Client.Vue;
using Client.Vue.Conversationss;
using Client.Vue.Paramètres;
using Client.Vue.Prospectss;
using Client.Vue.Scenarioss;
using Client.VueModel.Prospectss;
using Client.VueModel.Scenarioss;
using HandyControl.Controls;
using HandyControl.Data;
using System.DirectoryServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit.Primitives;

namespace Client.Vue
{
    /// <summary>
    /// Interaction logic for FenetrePrincipale.xaml
    /// </summary>
    public partial class FenetrePrincipale : System.Windows.Window
    {
        private SideMenuItem _previousSelectedItem;
        public SideMenuItem PreviousSelectedItem
        {
            get { return _previousSelectedItem; }
            set { _previousSelectedItem = value; }
        }
        public ProspectsVM ProspectsVM { get; }
        public ProspectsVM ProspectAvecConversationsVM { get; }
        public ScenariosVM ScenariosVM { get; }

        public FenetrePrincipale()
        {
            InitializeComponent();
            Loaded += OnMainWindowLoaded;

            ProspectsVM = new ProspectsVM(new Prospects());
            ScenariosVM = new ScenariosVM(new Scenarios());
            ProspectsVM?.SetProspects();
            ScenariosVM?.SetScenarios();
        }

        private void OnMainWindowLoaded(object sender, RoutedEventArgs e)
        {
            menuSelectedItem(accueilMenu);
            ContentFrame.Navigate(new PageAccueil(ContentFrame));
        }

        /// <summary>
        /// Permet de changer les proportions/couleurs des différents items du menu lors de sa sélection.
        /// </summary>
        /// <param name="item"></param>
        public void menuSelectedItem(SideMenuItem item)
        {
            if (PreviousSelectedItem != null)
            {
                PreviousSelectedItem.FontSize = 12;
                // Réduire l'icône précédente si nécessaire
                if (PreviousSelectedItem.Icon is Image previousIcon)
                {
                    previousIcon.Width = 25;
                    previousIcon.Height = 25;
                    previousIcon.Source = new BitmapImage(new Uri("pack://application:,,,/Ressources/iconeNavigationMenu/icone" + PreviousSelectedItem.Header + ".png"));
                    PreviousSelectedItem.Foreground = new SolidColorBrush(Colors.Black);
                }
            }

            item.IsSelected = true;
            item.FontSize = 14;
            PreviousSelectedItem = item;
            if (item.Icon is Image selectedIcon)
            {
                selectedIcon.Width = 30;
                selectedIcon.Height = 30;
                selectedIcon.Source = new BitmapImage(new Uri("pack://application:,,,/Ressources/iconeNavigationMenu/icone" + PreviousSelectedItem.Header + "Bleu.png"));
            }
            PreviousSelectedItem.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0070c0"));
        }

        private void SideMenuSelectionChanged(object sender, FunctionEventArgs<object> e)
        {
            if (e.Info is SideMenuItem selectedItem)
            {
                switch (selectedItem.Header.ToString())
                {
                    case "Accueil":
                        if(PreviousSelectedItem.Header.ToString() != "Accueil")
                            ContentFrame.Navigate(new PageAccueil(ContentFrame));
                        break;
                    case "Prospects":
                        if (PreviousSelectedItem.Header.ToString() != "Prospects")
                            ContentFrame.Navigate(new PageListeProspects(ContentFrame, ProspectsVM));
                        break;
                    case "Scénarios":
                        if (PreviousSelectedItem.Header.ToString() != "Scénarios")
                            ContentFrame.Navigate(new PageListeScenarios(ContentFrame, ScenariosVM));
                        break;
                    case "Conversations":
                        if (PreviousSelectedItem.Header.ToString() != "Conversations")                      
                            ContentFrame.Navigate(new PageListeConversations(ContentFrame, ProspectsVM));                       
                        break;
                    case "Paramètres":
                        if (PreviousSelectedItem.Header.ToString() != "Paramètres")
                            ContentFrame.Navigate(new PageParametre(ContentFrame));
                        break;
                    default:
                        break;
                }
                menuSelectedItem(selectedItem);
            }
        }
    }
}
