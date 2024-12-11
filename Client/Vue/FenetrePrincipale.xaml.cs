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

        private ProspectsVM _prospectsVM;

        private ScenariosVM _scenariosVM;

        /// <summary>
        /// Vue-Modèle des prospects
        /// </summary>
        public ProspectsVM ProspectsVM
        {
            get => _prospectsVM;
            set => _prospectsVM = value;
        }


        /// <summary>
        /// Vue-Modèle des scénarios
        /// </summary>
        public ScenariosVM ScenariosVM
        {
            get { return _scenariosVM; }
            set { _scenariosVM = value; }
        }

        public SideMenuItem PreviousSelectedItem
        {
            get { return _previousSelectedItem; }
            set { _previousSelectedItem = value; }
        }
        public ProspectsVM ProspectAvecConversationsVM { get; }


        public FenetrePrincipale()
        {
            InitializeComponent();

            ScenariosVM = new ScenariosVM(new Scenarios());

            ScenariosVM?.SetScenarios();

            Loaded += async (sender, e) => await OnMainWindowLoaded(sender, e);

        }

        private async Task OnMainWindowLoaded(object sender, RoutedEventArgs e)
        {
            await LoadProspects();
            menuSelectedItem(accueilMenu);
            ContentFrame.Navigate(new PageAccueil(ContentFrame, ProspectsVM));

        }
        private async Task LoadProspects()
        {
            ProspectsVM = new ProspectsVM(new Prospects());
            await ProspectsVM?.SetProspects();
            await ProspectsVM.RecupererProspectsAvecConversationEnCours(ProspectsVM.listProspectComplete.Select(p => p.model).ToList());
            ProspectsVM?.ChargerConversationsPourTousProspects();
        }

        /// <summary>
        /// Permet de changer les proportions/couleurs des différents items du menu lors de sa sélection.
        /// </summary>
        /// <param name="item"></param>
        public void menuSelectedItem(SideMenuItem item)
        {

            int fontSizeSelected = 14;
            int fontSize = 12;
            int iconSize = 25;
            int iconDefaultSize = 30;
            if (_previousSelectedItem != null)
            {
                _previousSelectedItem.FontSize = fontSize;
                // Réduire l'icône précédente si nécessaire
                if (PreviousSelectedItem.Icon is Image previousIcon)
                {

                    previousIcon.Width = iconSize;
                    previousIcon.Height = iconSize;
                    previousIcon.Source = new BitmapImage(new Uri("pack://application:,,,/Ressources/iconeNavigationMenu/icone" + _previousSelectedItem.Header + ".png"));
                    _previousSelectedItem.Foreground = new SolidColorBrush(Colors.Black);
                    _previousSelectedItem.IsSelected = false;
                }
            }

            item.IsSelected = true;

            item.FontSize = fontSizeSelected;
            _previousSelectedItem = item;
            if (item.Icon is Image selectedIcon)
            {
                selectedIcon.Width = iconDefaultSize;
                selectedIcon.Height = iconDefaultSize;
                selectedIcon.Source = new BitmapImage(new Uri("pack://application:,,,/Ressources/iconeNavigationMenu/icone" + _previousSelectedItem.Header + "Bleu.png"));
            }
            PreviousSelectedItem.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0070c0"));
        }

        private async void SideMenuSelectionChanged(object sender, FunctionEventArgs<object> e)
        {
            if (e.Info is SideMenuItem selectedItem)
            {
                menuSelectedItem(selectedItem);

                try
                {
                    await LoadProspects();
                    // Utilisation du dictionnaire via la fabrique pour naviguer
                    var page = PageMenuFactory.CreatePage(
                        selectedItem.Header.ToString(),
                        ContentFrame,
                        ProspectsVM,
                        ScenariosVM
                    );
                    ContentFrame.Navigate(page);
                }
                catch (ArgumentException ex)
                {
                    // Gérer les cas où le header n'est pas valide
                    HandyControl.Controls.MessageBox.Show(ex.Message, "Erreur de navigation", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}
